# Crumpled.VerifyOwnership.Dns

DNS providers for [Crumpled.VerifyOwnership](https://github.com/CrumpledDog/Crumpled.VerifyOwnership). With a
provider installed, the Verify Ownership dashboard can add and remove the DNS records Google Search Console and
Bing Webmaster Tools use to verify a domain.

| | Package | Purpose |
|---|---|---|
| <img src="https://raw.githubusercontent.com/CrumpledDog/Crumpled.VerifyOwnership.Dns/develop/v1/icons/icon-dns-cloudflare.svg" width="150" height="150" alt=""> | `Crumpled.VerifyOwnership.Dns.Cloudflare` | Cloudflare DNS |
| <img src="https://raw.githubusercontent.com/CrumpledDog/Crumpled.VerifyOwnership.Dns/develop/v1/icons/icon-dns-abstractions.svg" width="150" height="150" alt=""> | `Crumpled.VerifyOwnership.Dns.Abstractions` | The interface providers implement |

Providers support Umbraco 17, 18 and 19 and each have their own version: neither follows the other, nor the core package.

## Cloudflare

```bash
dotnet add package Crumpled.VerifyOwnership.Dns.Cloudflare
```

Create a Cloudflare API token with **Zone: Read** and **DNS: Edit**, limited to the zones you want to manage,
and give it to the site as a user secret or environment variable:

```bash
dotnet user-secrets set "Crumpled:VerifyOwnership:Dns:Cloudflare:ApiToken" "<token>"
```

| Setting (`Crumpled:VerifyOwnership:Dns:Cloudflare`) | Default | Purpose |
|---|---|---|
| `ApiToken` | none | Required. |
| `Zones` | every zone the token can see | Domain names to limit the provider to. |

## Contributing

Branch from `develop/v1` and open a pull request. See [CONTRIBUTING.md](CONTRIBUTING.md).
