# Crumpled.VerifyOwnership.Dns.Abstractions

![](https://raw.githubusercontent.com/CrumpledDog/Crumpled.VerifyOwnership.Dns/develop/v1/icons/icon-dns-abstractions.svg)

The interface a DNS provider implements to work with
[Crumpled.VerifyOwnership](https://github.com/CrumpledDog/Crumpled.VerifyOwnership). Sites don't install this
directly: it arrives with the core package and with each provider.

## Writing a provider

Implement `IDnsProvider` and register it from an Umbraco `IComposer`:

```csharp
builder.Services.AddTransient<IDnsProvider, MyDnsProvider>();
```

Set `SupportsComments` to true if the DNS host can store a note against a record.

A provider only reads and writes DNS records. The core package decides which records are verification records.
