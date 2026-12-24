using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.DependencyInjection;

namespace Crumpled.VerifyOwnership.Dns.Cloudflare;

public static class UmbracoBuilderExtensions
{
    public static IUmbracoBuilder AddCrumpledVerifyOwnershipCloudflareDns(this IUmbracoBuilder builder)
    {
        builder.Services.AddOptions<CloudflareDnsOptions>().BindConfiguration(CloudflareDnsOptions.SectionPath);
        builder.Services.AddHttpClient<CloudflareDnsProvider>(client =>
        {
            client.BaseAddress = new Uri("https://api.cloudflare.com/client/v4/");
            client.Timeout = TimeSpan.FromSeconds(20);
        });
        builder.Services.AddTransient<IDnsProvider>(services => services.GetRequiredService<CloudflareDnsProvider>());
        return builder;
    }
}
