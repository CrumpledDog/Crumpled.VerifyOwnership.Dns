#!/usr/bin/env bash
# Retargets the demo site at another Umbraco major. CI only: it edits tracked files in place.
# Usage: use-umbraco-version.sh <umbraco version> <target framework> <sdk version>
set -euo pipefail
version="$1" framework="$2" sdk="$3"
next=$(( ${version%%.*} + 1 ))

sed -i -E "s/(Include=\"Umbraco\.Cms(\.DevelopmentMode\.Backoffice)?\" Version=\")[^\"]+/\1[${version},${next}.0.0)/" Directory.Packages.props
sed -i -E "0,/<PropertyGroup>/s//<PropertyGroup><TargetFramework>${framework}<\/TargetFramework>/" src/*.DemoSite/*.DemoSite.csproj
printf '{ "sdk": { "rollForward": "latestFeature", "version": "%s" } }\n' "$sdk" > global.json
