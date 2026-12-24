namespace Crumpled.VerifyOwnership.Dns;

/// <summary>
/// A DNS host that records can be read from and written to. Implementations know nothing about search engines:
/// the caller decides which records to create and which are safe to delete.
/// </summary>
/// <remarks>
/// Methods throw <see cref="DnsProviderException"/> when the DNS host cannot be reached or refuses a request.
/// </remarks>
public interface IDnsProvider
{
    /// <summary>A short, stable, lowercase identifier such as <c>cloudflare</c>.</summary>
    string Key { get; }

    /// <summary>The name shown to editors.</summary>
    string DisplayName { get; }

    /// <summary>False when the settings needed to call the DNS host are missing.</summary>
    bool IsConfigured { get; }

    /// <summary>
    /// Whether the DNS host can store a note against a record. A provider that can't leaves this false and ignores
    /// <see cref="DnsRecordDraft.Comment"/>.
    /// </summary>
    bool SupportsComments => false;

    /// <summary>The domains this provider may manage.</summary>
    Task<IReadOnlyList<DnsZone>> GetZonesAsync(CancellationToken cancellationToken = default);

    /// <summary>Every record of one type in a zone.</summary>
    Task<IReadOnlyList<DnsRecord>> GetRecordsAsync(string zoneId, DnsRecordType type, CancellationToken cancellationToken = default);

    /// <summary>Creates a record. Verification records must be served as plain DNS, never proxied.</summary>
    Task<DnsRecord> CreateRecordAsync(string zoneId, DnsRecordDraft record, CancellationToken cancellationToken = default);

    /// <summary>Deletes a record by the id a previous read returned.</summary>
    Task DeleteRecordAsync(string zoneId, string recordId, CancellationToken cancellationToken = default);
}
