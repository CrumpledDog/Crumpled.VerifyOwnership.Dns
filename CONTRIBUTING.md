# Contributing

Branch from `develop/v1` as `feature/v1/<name>` or `hotfix/v1/<name>` and open a pull request.

| Branch | Releases |
|---|---|
| `develop/v1` | alpha prereleases |
| `beta/v1` | beta prereleases |
| `release/v1` | stable versions |

Releases are made by running the "Build and Package" workflow by hand. Versions come from
[Conventional Commits](https://www.conventionalcommits.org/).

Before pushing:

```bash
dotnet test
dotnet format --verify-no-changes
```
