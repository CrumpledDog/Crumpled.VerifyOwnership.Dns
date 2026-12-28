# Crumpled.VerifyOwnership.Dns

DNS providers for [Crumpled.VerifyOwnership](https://github.com/CrumpledDog/Crumpled.VerifyOwnership). With a
provider installed, the Verify Ownership dashboard can add and remove the DNS records Google Search Console and
Bing Webmaster Tools use to verify a domain.

| | Package | Purpose |
|---|---|---|
| <img src="https://raw.githubusercontent.com/CrumpledDog/Crumpled.VerifyOwnership.Dns/develop/v1/icons/icon-dns-cloudflare.svg" width="150" height="150" alt=""> | [`Crumpled.VerifyOwnership.Dns.Cloudflare`](src/Crumpled.VerifyOwnership.Dns.Cloudflare/README.md) | Cloudflare DNS |
| <img src="https://raw.githubusercontent.com/CrumpledDog/Crumpled.VerifyOwnership.Dns/develop/v1/icons/icon-dns-abstractions.svg" width="150" height="150" alt=""> | [`Crumpled.VerifyOwnership.Dns.Abstractions`](src/Crumpled.VerifyOwnership.Dns.Abstractions/README.md) | The interface providers implement |

Install the provider for your DNS host; its README covers setup.

Providers support Umbraco 17, 18 and 19 and each have their own version: neither follows the other, nor the core package.

## Contributing

Branch from `develop/v1` and open a pull request. See [CONTRIBUTING.md](CONTRIBUTING.md).
