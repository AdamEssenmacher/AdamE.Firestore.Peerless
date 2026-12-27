#!/usr/bin/env bash
# Packs AdamE.Firestore.Peerless, AdamE.Firestore.Peerless.Android and AdamE.Firestore.Peerless.iOS into a local NuGet
# feed (a folder), so an app can use Peerless as packages before anything is published. Needs macOS with Xcode and the
# android and ios workloads: the platform packages carry the shims (the Android AAR, the iOS xcframework), rebuilt
# here from source. All three share one version, which an app pins once.
#
#   scripts/pack-local.sh [--macos] <feed directory> [version]
#
# --macos packs the core and macOS package without the iOS or Android workloads.
#
# The version defaults to 0.1.0-local.<commit time>.g<commit> (scripts/local_version.py), so a package names the
# commit it was built from. A build of a later commit sorts higher, also after an amend, rebase or squash merge, and
# every local build sorts below the public 0.1.0-preview.N, so '--prerelease' picks neither an old build nor a local
# one over a published one. The time has one-second resolution: two commits made in the same second are ordered by
# their hashes, so the older build can sort higher, and only a pinned version is sure to pick the newer one. A tree
# with uncommitted changes needs an explicit version. Run both modes from the same clean revision without a version
# argument to share the core package. Explicit versions are single-use because they do not identify the source
# revision. Platform packages cannot be overwritten because NuGet caches packages by version.
set -euo pipefail

usage="usage: $0 [--macos] <feed directory> [version]"
mac_only=false
if [[ ${1:-} == --macos ]]; then
  mac_only=true
  shift
fi
[[ $# -ge 1 && $# -le 2 ]] || { echo "$usage" >&2; exit 2; }
root="$(cd "$(dirname "$0")/.." && pwd)"
mkdir -p "$1"
feed="$(cd "$1" && pwd)"

commit_version=false
if [[ $# -eq 2 ]]; then
  version="$2"
else
  if [[ -n "$(git -C "$root" status --porcelain --untracked-files=normal)" ]]; then
    echo "pack-local: the tree has uncommitted changes; commit them or pass a version" >&2
    exit 2
  fi
  version="$(python3 -B "$root/scripts/local_version.py")"
  commit_version=true
fi

# NuGet caches a package by its version, so one already restored on this Mac would shadow the new build.
cache="${NUGET_PACKAGES:-$HOME/.nuget/packages}"
lower_version="$(printf '%s' "$version" | tr '[:upper:]' '[:lower:]')"
if "$mac_only"; then
  projects=(AdamE.Firestore.Peerless AdamE.Firestore.Peerless.macOS)
else
  projects=(AdamE.Firestore.Peerless AdamE.Firestore.Peerless.Android AdamE.Firestore.Peerless.iOS)
fi
pending=()
for id in "${projects[@]}"; do
  lower_id="$(printf '%s' "$id" | tr '[:upper:]' '[:lower:]')"
  feed_package="$feed/$id.$version.nupkg"
  cache_dir="$cache/$lower_id/$lower_version"
  if "$commit_version" && [[ "$id" == AdamE.Firestore.Peerless && -f "$feed_package" ]]; then
    if [[ -e "$cache_dir" ]] && ! cmp -s "$feed_package" "$cache_dir/$lower_id.$lower_version.nupkg"; then
      echo "pack-local: $id $version in the NuGet cache does not match $feed_package" >&2
      exit 2
    fi
    continue
  fi
  if [[ -e "$feed_package" || -e "$cache_dir" ]]; then
    echo "pack-local: $id $version is already in $feed or the NuGet cache; pick another version" >&2
    exit 2
  fi
  pending+=("$id")
done

# Into a folder of its own first, so a failed pack leaves nothing in the feed.
out="$(mktemp -d)"
trap 'rm -rf "$out"' EXIT
# From the repository, so its global.json picks the SDK and workloads, wherever the script is run from.
cd "$root"
for project in "${pending[@]}"; do
  dotnet pack "src/$project/$project.csproj" -c Release -p:Version="$version" -o "$out"
done
# NuGet names a file by the normalized version, which for one drops build metadata (+test1), so the names of what was
# packed are read from the files and not made from $version.
packed="/$(cd "$out" && printf '%s/' *.nupkg)"
mv "$out"/*.nupkg "$feed"/
echo "pack-local: packed $version into $feed"

# Older scripts named local builds 0.1.0-preview.g<commit>, which sorts above every 0.1.0-local.* build and above
# every public preview, so '--prerelease' would keep installing them. Said last, where the pack output can't bury it.
# Only that exact shape of name counts (the scripts used 8 and 12 hex digits), and never a package just packed:
# an explicit version such as 0.1.0-preview.green is the caller's own choice. The warning doesn't compare them with
# the version just packed, which an explicit version such as 1.0.0 can outrank.
old_name='^AdamE\.Firestore\.Peerless(\.Android|\.iOS|\.macOS)?\.0\.1\.0-preview\.g[0-9a-f]{7,40}\.nupkg$'
stale=()
for package in "$feed"/AdamE.Firestore.Peerless*-preview.g*.nupkg; do
  name="$(basename "$package")"
  [[ -e "$package" && "$name" =~ $old_name && "$packed" != *"/$name/"* ]] && stale+=("$package")
done
if [[ ${#stale[@]} -gt 0 ]]; then
  {
    echo "pack-local: warning: $feed holds packages from an older naming that '--prerelease' picks over every"
    echo "pack-local: 0.1.0-local.* build and every public 0.1.0-preview.N. Delete them:"
    printf '  %s\n' "${stale[@]}"
  } >&2
fi
