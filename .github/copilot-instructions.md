# Agent instructions - Crumpled.VerifyOwnership.Dns

DNS providers for the Crumpled.VerifyOwnership Umbraco package. See [README.md](../README.md).

## Shape

```
src/
  Crumpled.VerifyOwnership.Dns.Abstractions/        - IDnsProvider and its models. No Umbraco dependency.
  Crumpled.VerifyOwnership.Dns.Cloudflare/          - the Cloudflare provider
  Crumpled.VerifyOwnership.Dns.Cloudflare.DemoSite/ - Umbraco 17 site, CI-only fixture
tests/
```

## One line, several Umbraco majors

There is one branch line (`develop/v1`, `release/v1`); the `v1` is this repository's package major, not an
Umbraco one. One `net10.0` build serves Umbraco 17, 18 and 19, and CI installs the packed packages into a site on
each. Supporting a new Umbraco major means widening the `Umbraco.Cms.Core` range in `Directory.Packages.props`
and adding it to the CI matrix.

Releasing for a new Umbraco major needs a change in the provider's folder too, or no version is produced.

The core package keeps its own reference to Abstractions on each of its branch lines. A breaking change to
`IDnsProvider` is a new major of these packages and needs a core release to match.

## Rules

- Each package is versioned on its own, from the commits that touch its folder (see CONTRIBUTING.md). Keep a commit
  to one package where possible, and never pass `PackageVersion` to `dotnet`.
- Providers only read and write DNS. Which records are verification records is the core package's decision.
- Credentials are never logged, returned or put in an exception message.
- Each provider has its own README and its own pair of Marketplace files, suffixed with its package id in lowercase
  (see CONTRIBUTING.md). The root README only lists the packages.
- A new option needs the property, an entry in `appsettings-schema.*.json` and a row in the README table.
- `dotnet format --verify-no-changes` must pass.
- Never commit straight to `develop/v1`; use `feature/v1/<name>` and a pull request.
- Commit messages drive the version. Never start a line of a commit body with `BREAKING CHANGE` unless it is one.
