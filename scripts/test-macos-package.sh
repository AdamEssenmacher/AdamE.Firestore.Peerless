#!/usr/bin/env bash
# Run from the release checkout with a verified feed and its version.
# Build a native macOS consumer, then exercise its DLLs and Swift sources offline.
set -euo pipefail
feed=$(cd "$1" && pwd)
version=$2
PYTHONPATH=scripts python3 -B -c 'import preview, sys; preview.check_version(sys.argv[1])' "$version"
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
export NUGET_PACKAGES="$work/packages"
app="$work/consumer"
mkdir "$app"
cp tests/consumers/macOS/{Consumer.csproj,Consumer.cs,NuGet.Config} "$app/"
PEERLESS_FEED="$feed" dotnet restore "$app" --configfile "$app/NuGet.Config" -p:PeerlessVersion="$version" --no-http-cache
dotnet build "$app" -c Release --no-restore -p:PeerlessVersion="$version"
export PeerlessMacConsumer="$app/bin/Release/net11.0-macos"
for id in AdamE.Firestore.Peerless AdamE.Firestore.Peerless.macOS; do
  lower=$(echo "$id" | tr '[:upper:]' '[:lower:]')
  package="$NUGET_PACKAGES/$lower/$version"
  cmp "$feed/$id.$version.nupkg" "$package/$lower.$version.nupkg"
  cmp "$package"/lib/*/"$id.dll" "$PeerlessMacConsumer/$id.dll"
done
swift=$(dotnet msbuild "$app/Consumer.csproj" -p:PeerlessVersion="$version" -getProperty:PeerlessMacSwiftPackage)
[[ "$swift" -ef "$NUGET_PACKAGES/adame.firestore.peerless.macos/$version/swift/PeerlessMacNative" ]]

# MacHost resolves its local dependency two levels up. Recreate that layout
# without copying any Peerless library sources or build outputs from the checkout.
root="$work/fixture"
suite=tests/AdamE.Firestore.Peerless.Tests.macOS
mkdir -p "$root/$suite" "$root/tests/MacHost" "$root/scripts"
cp -R "$swift/." "$root/"
cp global.json Directory.Build.props Directory.Packages.props "$root/"
cp -R tests/MacHost/{Package.swift,Sources} "$root/tests/MacHost/"
cp "$suite"/*.cs "$suite"/*.csproj "$root/$suite/"
cp scripts/test-macos-managed.sh "$root/scripts/"
"$root/scripts/test-macos-managed.sh"
