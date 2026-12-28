# Contributing

Branch from `develop/v1` as `feature/v1/<name>` or `hotfix/v1/<name>` and open a pull request.

| Branch | Releases |
|---|---|
| `develop/v1` | alpha prereleases |
| `beta/v1` | beta prereleases |
| `release/v1` | stable versions |

Releases are made by running the "Build and Package" workflow by hand, once per package. Publishing to nuget.org
works from `release/v1`, or `beta/v1` for betas.

## Versions

Each package has its own version and tags (`abstractions-v1.0.0`, `cloudflare-v1.2.0`), calculated from
[Conventional Commits](https://www.conventionalcommits.org/) that touch its folder under `src/`. A change outside
those folders, such as a dependency range in `Directory.Packages.props`, releases nothing on its own: include a
change in the package folder (a note in its README will do) in the same commit.

The provider depends on the latest released Abstractions, so when both have changed, release Abstractions first.

## Umbraco Marketplace

Each provider has its own listing, read from two files in the repository root named after its package id in lowercase:

- `umbraco-marketplace-<package id>.json`: written by hand.
- `umbraco-marketplace-readme-<package id>.md`: generated from the provider's own `README.md` by `dotnet pack`. Commit it.

Give only providers the `umbraco-marketplace` package tag. Abstractions isn't installed directly, so it isn't listed.

## Before pushing


```bash
dotnet test
dotnet format --verify-no-changes
```
