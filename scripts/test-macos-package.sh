#!/usr/bin/env bash
# Run from the release checkout. Only the macOS package comes from the candidate feed.
set -euo pipefail
feed=$(cd "$1" && pwd)
version=$2
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
export NUGET_PACKAGES="$work/packages"
mac="$NUGET_PACKAGES/adame.firestore.peerless.macos/$version"
core="$NUGET_PACKAGES/adame.firestore.peerless/$version"
mkdir "$work/consumer"
cat > "$work/consumer/App.csproj" <<XML
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0-macos</TargetFramework>
    <SupportedOSPlatformVersion>14.0</SupportedOSPlatformVersion>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="AdamE.Firestore.Peerless.macOS" Version="[$version]" />
  </ItemGroup>
</Project>
XML
echo 'public class App(AdamE.Firestore.Peerless.macOS.PeerlessFirestore db) { public object Client => db; }' > "$work/consumer/App.cs"
dotnet restore "$work/consumer" --source "$feed" --source https://api.nuget.org/v3/index.json --no-http-cache
dotnet build "$work/consumer" -c Release --no-restore
cmp "$feed/AdamE.Firestore.Peerless.macOS.$version.nupkg" "$mac/adame.firestore.peerless.macos.$version.nupkg"
swift=$(dotnet msbuild "$work/consumer/App.csproj" -getProperty:PeerlessMacSwiftPackage)
[[ "$swift" -ef "$mac/swift/PeerlessMacNative" ]]
# Reuse the offline Firebase suite with the restored assemblies and native sources.
# A plain console test host avoids requiring an app signing identity.
cp global.json Directory.Build.props Directory.Packages.props "$work/"
mkdir -p "$work/tests/MacHost" "$work/scripts"
cp -R tests/MacHost/Sources "$work/tests/MacHost/"
sed 's|path: "../.."|path: "../../swift/PeerlessMacNative"|' tests/MacHost/Package.swift > "$work/tests/MacHost/Package.swift"
ln -s "$mac/swift" "$work/swift"
cp scripts/test-macos-managed.sh "$work/scripts/"
suite=tests/AdamE.Firestore.Peerless.Tests.macOS
mkdir "$work/$suite"
echo '[assembly: System.Runtime.Versioning.SupportedOSPlatform("macos14.0")]' > "$work/$suite/Platform.cs"
cp "$suite"/*.cs "$work/$suite/"
sed -e "s|<Compile Include=.*|<Reference Include=\"$mac/lib/net11.0-macos*/AdamE.Firestore.Peerless.macOS.dll\" />|" \
    -e "s|<ProjectReference Include=.*|<Reference Include=\"$core/lib/net11.0/AdamE.Firestore.Peerless.dll\" />|" \
    "$suite"/*.csproj > "$work/$suite/Tests.csproj"
"$work/scripts/test-macos-managed.sh"
