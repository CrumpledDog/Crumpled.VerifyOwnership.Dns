using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace Crumpled.VerifyOwnership.Dns.Cloudflare.Composers
{
    // Umbraco discovers composers automatically, so installing the package is enough.
    public class CrumpledVerifyOwnershipDnsCloudflareComposer : IComposer
    {
        public void Compose(IUmbracoBuilder builder) => builder.AddCrumpledVerifyOwnershipCloudflareDns();
    }
}
