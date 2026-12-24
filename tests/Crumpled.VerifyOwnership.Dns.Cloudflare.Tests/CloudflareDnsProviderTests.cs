using System.Net;
using System.Text;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace Crumpled.VerifyOwnership.Dns.Cloudflare.Tests;

public class CloudflareDnsProviderTests
{
    private readonly FakeHandler _handler = new();
    private readonly CloudflareDnsOptions _options = new() { ApiToken = "test-token" };

    private CloudflareDnsProvider Provider()
    {
        var monitor = Substitute.For<IOptionsMonitor<CloudflareDnsOptions>>();
        monitor.CurrentValue.Returns(_options);
        return new CloudflareDnsProvider(new HttpClient(_handler) { BaseAddress = new Uri("https://api.example.test/client/v4/") }, monitor);
    }

    [Fact]
    public async Task GetZones_ReadsEveryPageAndSendsTheToken()
    {
        _handler.Reply("""{"success":true,"result":[{"id":"2","name":"example.org"}],"result_info":{"total_pages":2}}""");
        _handler.Reply("""{"success":true,"result":[{"id":"1","name":"example.com"}],"result_info":{"total_pages":2}}""");

        var zones = await Provider().GetZonesAsync();

        Assert.Equal(["example.com", "example.org"], zones.Select(z => z.Name));
        Assert.EndsWith("zones?per_page=50&page=2", _handler.Requests[1].Url);
        Assert.Equal("Bearer test-token", _handler.Requests[0].Authorization);
    }

    [Fact]
    public async Task GetZones_HonoursTheAllowList()
    {
        _options.Zones = ["EXAMPLE.ORG."];
        _handler.Reply("""{"success":true,"result":[{"id":"1","name":"example.com"},{"id":"2","name":"example.org"}]}""");

        var zone = Assert.Single(await Provider().GetZonesAsync());

        Assert.Equal("example.org", zone.Name);
    }

    [Theory]
    [InlineData("\\\"google-site-verification=abc\\\"", "google-site-verification=abc")]
    [InlineData("google-site-verification=abc", "google-site-verification=abc")]
    [InlineData("\\\"google-site-\\\" \\\"verification=abc\\\"", "google-site-verification=abc")]
    public async Task GetRecords_UnquotesTextValues(string content, string expected)
    {
        _handler.Reply($$"""{"success":true,"result":[{"id":"r1","name":"example.com","content":"{{content}}"}]}""");

        var record = Assert.Single(await Provider().GetRecordsAsync("z1", DnsRecordType.Txt));

        Assert.Equal(expected, record.Value);
        Assert.Contains("zones/z1/dns_records?type=TXT", _handler.Requests[0].Url);
    }

    [Fact]
    public async Task CreateRecord_QuotesTextAndNeverProxies()
    {
        _handler.Reply("""{"success":true,"result":{"id":"r1","name":"example.com","content":"\"value\""}}""");

        var record = await Provider().CreateRecordAsync("z1", new DnsRecordDraft { Type = DnsRecordType.Txt, Name = "example.com", Value = "value" });

        Assert.Equal("value", record.Value);
        Assert.Contains("\"content\":\"\\u0022value\\u0022\"", _handler.Requests[0].Body);
        Assert.Contains("\"proxied\":false", _handler.Requests[0].Body);
    }

    [Theory]
    [InlineData("Added for Alice", true)]
    [InlineData(" ", false)]
    [InlineData(null, false)]
    public async Task CreateRecord_SendsACommentOnlyWhenThereIsOne(string? comment, bool sent)
    {
        _handler.Reply("""{"success":true,"result":{"id":"r1","name":"example.com","content":"value","comment":"Added for Alice","created_on":"2026-01-02T03:04:05.123456Z"}}""");

        var record = await Provider().CreateRecordAsync("z1", new DnsRecordDraft { Type = DnsRecordType.Txt, Name = "example.com", Value = "value", Comment = comment });

        Assert.Equal("Added for Alice", record.Comment);
        Assert.Equal(2026, record.CreatedOn?.Year);
        Assert.Equal(sent, _handler.Requests[0].Body.Contains("\"comment\":", StringComparison.Ordinal));
    }

    [Fact]
    public async Task DeleteRecord_EscapesTheIds()
    {
        _handler.Reply("""{"success":true,"result":{"id":"r1"}}""");

        await Provider().DeleteRecordAsync("z1", "../other");

        Assert.EndsWith("zones/z1/dns_records/..%2Fother", _handler.Requests[0].Url);
    }

    [Fact]
    public async Task Refusals_CarryCloudflaresReasonButNotTheToken()
    {
        _handler.Reply("""{"success":false,"errors":[{"message":"Invalid access token"}]}""", HttpStatusCode.Forbidden);

        var error = await Assert.ThrowsAsync<DnsProviderException>(() => Provider().GetZonesAsync());

        Assert.Contains("Invalid access token", error.Message);
        Assert.DoesNotContain("test-token", error.ToString());
    }

    [Fact]
    public async Task UnreadableResponses_BecomeProviderErrors()
    {
        _handler.Reply("<html></html>", HttpStatusCode.BadGateway);

        await Assert.ThrowsAsync<DnsProviderException>(() => Provider().GetZonesAsync());
    }

    [Fact]
    public async Task WithoutAToken_NothingIsSent()
    {
        _options.ApiToken = " ";

        Assert.False(Provider().IsConfigured);
        await Assert.ThrowsAsync<DnsProviderException>(() => Provider().GetZonesAsync());
        Assert.Empty(_handler.Requests);
    }

    private sealed class FakeHandler : HttpMessageHandler
    {
        private readonly Queue<(string Body, HttpStatusCode Status)> _replies = new();

        public List<(string Url, string? Authorization, string Body)> Requests { get; } = [];

        public void Reply(string body, HttpStatusCode status = HttpStatusCode.OK) => _replies.Enqueue((body, status));

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = request.Content is null ? string.Empty : await request.Content.ReadAsStringAsync(cancellationToken);
            Requests.Add((request.RequestUri!.AbsoluteUri, request.Headers.Authorization?.ToString(), body));
            var reply = _replies.Dequeue();
            return new HttpResponseMessage(reply.Status) { Content = new StringContent(reply.Body, Encoding.UTF8, "application/json") };
        }
    }
}
