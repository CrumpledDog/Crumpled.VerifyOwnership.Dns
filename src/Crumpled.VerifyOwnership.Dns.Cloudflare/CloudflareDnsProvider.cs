using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;

namespace Crumpled.VerifyOwnership.Dns.Cloudflare;

/// <summary>Reads and writes DNS records through the Cloudflare API (v4).</summary>
public class CloudflareDnsProvider : IDnsProvider
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _client;
    private readonly IOptionsMonitor<CloudflareDnsOptions> _options;

    public CloudflareDnsProvider(HttpClient client, IOptionsMonitor<CloudflareDnsOptions> options)
    {
        _client = client;
        _options = options;
    }

    public string Key => "cloudflare";

    public string DisplayName => "Cloudflare";

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_options.CurrentValue.ApiToken);

    public bool SupportsComments => true;

    public async Task<IReadOnlyList<DnsZone>> GetZonesAsync(CancellationToken cancellationToken = default)
    {
        var zones = await GetAllPagesAsync<ZoneResult>("zones?per_page=50", cancellationToken);
        var allowed = _options.CurrentValue.Zones
            .Where(z => !string.IsNullOrWhiteSpace(z))
            .Select(z => z.Trim().TrimEnd('.'))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return zones
            .Where(z => allowed.Count == 0 || allowed.Contains(z.Name))
            .Select(z => new DnsZone { Id = z.Id, Name = z.Name })
            .OrderBy(z => z.Name, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public async Task<IReadOnlyList<DnsRecord>> GetRecordsAsync(string zoneId, DnsRecordType type, CancellationToken cancellationToken = default)
    {
        var records = await GetAllPagesAsync<RecordResult>(
            $"{RecordsPath(zoneId)}?type={TypeName(type)}&per_page=100",
            cancellationToken);

        return records.Select(r => ToRecord(r, type)).ToArray();
    }

    public async Task<DnsRecord> CreateRecordAsync(string zoneId, DnsRecordDraft record, CancellationToken cancellationToken = default)
    {
        var body = new Dictionary<string, object>
        {
            ["type"] = TypeName(record.Type),
            ["name"] = record.Name,
            ["content"] = record.Type == DnsRecordType.Txt ? Quote(record.Value) : record.Value,
            ["ttl"] = 1, // Cloudflare's "automatic"
            ["proxied"] = false,
        };
        if (!string.IsNullOrWhiteSpace(record.Comment))
        {
            body["comment"] = record.Comment.Trim();
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, RecordsPath(zoneId)) { Content = JsonContent.Create(body, options: Json) };
        var response = await SendAsync<RecordResult>(request, cancellationToken);

        return ToRecord(response.Result ?? throw new DnsProviderException("Cloudflare did not return the new record."), record.Type);
    }

    public async Task DeleteRecordAsync(string zoneId, string recordId, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Delete, $"{RecordsPath(zoneId)}/{Uri.EscapeDataString(recordId)}");
        await SendAsync<JsonElement>(request, cancellationToken);
    }

    private static string RecordsPath(string zoneId) => $"zones/{Uri.EscapeDataString(zoneId)}/dns_records";

    private static string TypeName(DnsRecordType type) => type switch
    {
        DnsRecordType.Txt => "TXT",
        DnsRecordType.Cname => "CNAME",
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unsupported record type."),
    };

    private static DnsRecord ToRecord(RecordResult result, DnsRecordType type) => new()
    {
        Id = result.Id,
        Type = type,
        Name = result.Name.TrimEnd('.'),
        Value = type == DnsRecordType.Txt ? Unquote(result.Content) : result.Content.TrimEnd('.'),
        Comment = string.IsNullOrWhiteSpace(result.Comment) ? null : result.Comment,
        CreatedOn = result.CreatedOn,
    };

    private static string Quote(string value) =>
        "\"" + value.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal) + "\"";

    // TXT content is one or more quoted strings (RFC 1035) which together make up the value. Records created
    // without quotes come back as they are.
    private static string Unquote(string content)
    {
        var text = content.Trim();
        if (text.Length < 2 || text[0] != '"' || text[^1] != '"')
        {
            return content;
        }

        var value = new StringBuilder();
        var quoted = false;
        for (var i = 0; i < text.Length; i++)
        {
            if (quoted && text[i] == '\\' && i + 1 < text.Length)
            {
                value.Append(text[++i]);
            }
            else if (text[i] == '"')
            {
                quoted = !quoted;
            }
            else if (quoted)
            {
                value.Append(text[i]);
            }
        }

        return value.ToString();
    }

    private async Task<List<T>> GetAllPagesAsync<T>(string path, CancellationToken cancellationToken)
    {
        var results = new List<T>();
        var page = 1;
        int totalPages;

        do
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{path}&page={page}");
            var response = await SendAsync<List<T>>(request, cancellationToken);
            results.AddRange(response.Result ?? []);
            totalPages = response.ResultInfo?.TotalPages ?? 1;
            page++;
        }
        while (page <= totalPages);

        return results;
    }

    private async Task<Envelope<T>> SendAsync<T>(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = _options.CurrentValue.ApiToken;
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new DnsProviderException("The Cloudflare API token is not configured.");
        }

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.Trim());

        try
        {
            using var response = await _client.SendAsync(request, cancellationToken);
            var envelope = await response.Content.ReadFromJsonAsync<Envelope<T>>(Json, cancellationToken);

            if (!response.IsSuccessStatusCode || envelope is not { Success: true })
            {
                var reasons = string.Join(" ", envelope?.Errors?.Select(e => e.Message) ?? []);
                throw new DnsProviderException($"Cloudflare refused the request ({(int)response.StatusCode}). {reasons}".TrimEnd());
            }

            return envelope;
        }
        catch (JsonException ex)
        {
            throw new DnsProviderException("Cloudflare returned a response that could not be read.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new DnsProviderException("Cloudflare could not be reached.", ex);
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new DnsProviderException("Cloudflare did not respond in time.", ex);
        }
    }

    private sealed record Envelope<T>
    {
        public bool Success { get; init; }

        public T? Result { get; init; }

        public List<ApiError>? Errors { get; init; }

        [System.Text.Json.Serialization.JsonPropertyName("result_info")]
        public ResultInfo? ResultInfo { get; init; }
    }

    private sealed record ApiError(string Message);

    private sealed record ResultInfo
    {
        [System.Text.Json.Serialization.JsonPropertyName("total_pages")]
        public int TotalPages { get; init; }
    }

    private sealed record ZoneResult(string Id, string Name);

    private sealed record RecordResult(string Id, string Name, string Content, string? Comment = null, [property: JsonPropertyName("created_on")] DateTimeOffset? CreatedOn = null);
}
