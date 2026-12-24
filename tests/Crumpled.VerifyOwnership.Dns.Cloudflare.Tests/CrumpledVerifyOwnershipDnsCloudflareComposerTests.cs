using Crumpled.VerifyOwnership.Dns.Cloudflare.Composers;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Umbraco.Cms.Core.DependencyInjection;

namespace Crumpled.VerifyOwnership.Dns.Cloudflare.Tests;

public class CrumpledVerifyOwnershipDnsCloudflareComposerTests
{
    [Fact]
    public void Compose_RegistersWithoutError()
    {
        var builder = Substitute.For<IUmbracoBuilder>();
        builder.Services.Returns(new ServiceCollection());

        new CrumpledVerifyOwnershipDnsCloudflareComposer().Compose(builder);
    }
}
