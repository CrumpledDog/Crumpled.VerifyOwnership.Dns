#!/usr/bin/env bash
# Prints the version semantic-release would give one package next, or nothing if it has no releasable commits.
# Usage: versioning/next-version.sh <abstractions|cloudflare> [--release]
# --release creates and pushes the package's tag instead of only calculating.
set -euo pipefail
root="$(git rev-parse --show-toplevel)"
case "$1" in
  abstractions) folder="$root/src/Crumpled.VerifyOwnership.Dns.Abstractions" ;;
  cloudflare) folder="$root/src/Crumpled.VerifyOwnership.Dns.Cloudflare" ;;
  *) echo "Unknown package '$1'" >&2; exit 2 ;;
esac
mode="--dry-run"
[ "${2:-}" = "--release" ] && mode=""

export VERSION_FILE="$(mktemp)"
cd "$folder"
"$root/versioning/node_modules/.bin/semantic-release" $mode >&2
cat "$VERSION_FILE"
