namespace Crumpled.VerifyOwnership.Dns.Cloudflare;

public class CloudflareDnsOptions
{
    public const string SectionPath = "Crumpled:VerifyOwnership:Dns:Cloudflare";

    /// <summary>An API token with Zone Read and DNS Edit. Keep it in user secrets or an environment variable.</summary>
    public string? ApiToken { get; set; }

    /// <summary>Domain names to limit the provider to. Empty means every zone the token can see.</summary>
    public string[] Zones { get; set; } = [];
}
