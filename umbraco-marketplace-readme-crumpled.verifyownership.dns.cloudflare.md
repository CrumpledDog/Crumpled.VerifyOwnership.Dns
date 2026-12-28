# Crumpled.VerifyOwnership.Dns.Cloudflare

![](https://raw.githubusercontent.com/CrumpledDog/Crumpled.VerifyOwnership.Dns/develop/v1/icons/icon-dns-cloudflare.svg)

Cloudflare DNS for [Crumpled.VerifyOwnership](https://github.com/CrumpledDog/Crumpled.VerifyOwnership). With it
installed, the Verify Ownership dashboard in Umbraco can add and remove the DNS records Google Search Console and
Bing Webmaster Tools use to verify a domain. It supports Umbraco 17, 18 and 19.

## Installation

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

This package lives in [Crumpled.VerifyOwnership.Dns](https://github.com/CrumpledDog/Crumpled.VerifyOwnership.Dns), along with the other DNS providers.
