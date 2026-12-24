namespace Crumpled.VerifyOwnership.Dns;

/// <summary>The record types used for ownership verification.</summary>
public enum DnsRecordType
{
    /// <summary>A text record.</summary>
    Txt,

    /// <summary>A canonical name (alias) record.</summary>
    Cname,
}

/// <summary>A domain the provider can manage.</summary>
public sealed record DnsZone
{
    /// <summary>The provider's identifier for the zone.</summary>
    public required string Id { get; init; }

    /// <summary>The domain name, for example <c>example.com</c>.</summary>
    public required string Name { get; init; }
}

/// <summary>A record to be created.</summary>
public sealed record DnsRecordDraft
{
    /// <summary>The record type.</summary>
    public required DnsRecordType Type { get; init; }

    /// <summary>The fully qualified name, without a trailing dot.</summary>
    public required string Name { get; init; }

    /// <summary>The value, without any surrounding quotes.</summary>
    public required string Value { get; init; }

    /// <summary>An optional note to store with the record, for providers that support comments.</summary>
    public string? Comment { get; init; }
}

/// <summary>A record that exists in a zone.</summary>
public sealed record DnsRecord
{
    /// <summary>The provider's identifier for the record.</summary>
    public required string Id { get; init; }

    /// <summary>The record type.</summary>
    public required DnsRecordType Type { get; init; }

    /// <summary>The fully qualified name, without a trailing dot.</summary>
    public required string Name { get; init; }

    /// <summary>The value, without any surrounding quotes.</summary>
    public required string Value { get; init; }

    /// <summary>An optional note to store with the record, for providers that support comments.</summary>
    public string? Comment { get; init; }

    /// <summary>When the DNS host says the record was created, if it says.</summary>
    public DateTimeOffset? CreatedOn { get; init; }
}
