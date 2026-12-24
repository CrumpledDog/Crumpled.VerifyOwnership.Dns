namespace Crumpled.VerifyOwnership.Dns;

/// <summary>
/// A DNS host could not be reached or refused a request. The message is shown to backoffice users, so it must
/// never contain credentials.
/// </summary>
public class DnsProviderException : Exception
{
    /// <summary>Creates the exception.</summary>
    public DnsProviderException(string message)
        : base(message)
    {
    }

    /// <summary>Creates the exception with the underlying cause.</summary>
    public DnsProviderException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
