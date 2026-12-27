#!/usr/bin/env bash
# Offline checks of the local package version and of pack-local.sh's warning, with a stand-in for dotnet.
set -euo pipefail
root="$(cd "$(dirname "$0")/.." && pwd)"
scratch="$(mktemp -d)"
trap 'rm -rf "$scratch"' EXIT
fail() { echo "test-local-version: $1" >&2; exit 1; }

# A rewritten commit is newer but no further along: the count stays at 2 through an amend and drops in a squash.
repo="$scratch/repo"
git init -q "$repo"
# A developer may hide untracked files in git status, but the SDK still compiles new source files.
git -C "$repo" config status.showUntrackedFiles no
mkdir "$repo/scripts"
cp "$root/scripts/"{pack-local.sh,local_version.py} "$repo/scripts/"
git -C "$repo" add scripts
# Only the commit made with -S below is signed, and by the stand-in: not whatever this machine's own git config signs
# with (commit.gpgsign), nor through another format's signer (gpg.format=ssh), which gpg.program doesn't replace.
git -C "$repo" config commit.gpgsign false
git -C "$repo" config gpg.format openpgp
commit() { GIT_COMMITTER_DATE="$1" git -C "$repo" -c user.name=t -c user.email=t@example.com commit -q --allow-empty "${@:2}"; }
version() { python3 -B -c 'import sys; from local_version import local_version; print(local_version(sys.argv[1]))' "$repo"; }
export PYTHONPATH="$root/scripts"
commit "2026-01-02T03:04:05+00:00" -m one
commit "2026-01-02T23:30:00-02:00" -m two
before="$(version)"
[[ "$before" == "0.1.0-local.20260103013000.g$(git -C "$repo" rev-parse --short=8 HEAD)" ]] || fail "unexpected version $before"
commit "2026-01-03T01:30:01+00:00" --amend -m amended
amended="$(version)"
git -C "$repo" reset -q --soft HEAD~1
commit "2026-01-03T09:00:00+00:00" --amend -m squashed
squashed="$(version)"
[[ "$before" < "$amended" && "$amended" < "$squashed" ]] || fail "$before, $amended and $squashed are out of order"
[[ "$squashed" < "0.1.0-preview.1" ]] || fail "$squashed sorts above a public preview"

# A tree with uncommitted changes isn't the commit, so a build of it doesn't get the commit's name.
touch "$repo/untracked"
[[ "$(version)" == "$squashed.dirty" ]] || fail "an untracked file gave $(version), not $squashed.dirty"
git -C "$repo" add untracked
[[ "$(version)" == "$squashed.dirty" ]] || fail "a staged file gave $(version), not $squashed.dirty"
git -C "$repo" rm -q -f --cached untracked
rm "$repo/untracked"
[[ "$(version)" == "$squashed" ]] || fail "the clean tree gave $(version), not $squashed"

# With log.showSignature set, git puts what the verifier says about a signed commit before the time it was asked for.
cat > "$scratch/gpg" <<'STUB'
#!/usr/bin/env bash
# Stands in for gpg: signs with a fixed block and, asked to verify, talks on stderr as gpg does.
for arg in "$@"; do
  if [[ $arg == --verify ]]; then
    echo "gpg: Signature made by a stand-in" >&2
    echo "[GNUPG:] GOODSIG 0000000000000000 stand-in"
    exit 0
  fi
done
cat > /dev/null
echo "[GNUPG:] SIG_CREATED D 1 8 00 0 0000000000000000000000000000000000000000" >&2
printf '%s\n' "-----BEGIN PGP SIGNATURE-----" "" "c3RhbmQtaW4=" "-----END PGP SIGNATURE-----"
STUB
chmod +x "$scratch/gpg"
git -C "$repo" config gpg.program "$scratch/gpg"
git -C "$repo" config log.showSignature true
commit "2026-01-04T00:00:00+00:00" -S -m signed
[[ "$(git -C "$repo" log -1 --format=%cd)" == *stand-in* ]] || fail "the stand-in verifier was not run"
signed="$(version)"
[[ "$signed" == "0.1.0-local.20260104000000.g$(git -C "$repo" rev-parse --short=8 HEAD)" ]] || fail "unexpected version of a signed commit: $signed"

# pack-local.sh points out packages from the old naming, which it would otherwise lose to.
bin="$scratch/bin"
mkdir "$bin" "$scratch/feed"
cat > "$bin/dotnet" <<'STUB'
#!/usr/bin/env bash
# dotnet pack <project> -c Release -p:Version=<version> -o <directory>
# As NuGet does, names the file by the normalized version, which has no build metadata (+test1).
project="$(basename "$2" .csproj)"
version="${5#-p:Version=}"
touch "$7/$project.${version%%+*}.nupkg"
STUB
chmod +x "$bin/dotnet"
# The default pack must refuse the same tree that local_version marks dirty.
pack_default() { PATH="$bin:$PATH" NUGET_PACKAGES="$scratch/cache" "$repo/scripts/pack-local.sh" "$scratch/default" 2>&1; }
touch "$repo/Extra.cs"
if log="$(pack_default)"; then
  fail "packed a default version with untracked source: $log"
fi
[[ "$log" == *"uncommitted changes"* ]] || fail "unexpected reason for refusing the pack: $log"
rm "$repo/Extra.cs"
pack_default > /dev/null
[[ -f "$scratch/default/AdamE.Firestore.Peerless.$signed.nupkg" ]] || fail "clean pack did not use $signed"

pack() { PATH="$bin:$PATH" NUGET_PACKAGES="$scratch/cache" "$root/scripts/pack-local.sh" "$scratch/feed" "$1" 2>&1; }
log="$(pack 0.1.0-local.1)"
[[ "$log" != *warning* ]] || fail "warned about a feed with nothing old in it: $log"
# An explicit version that only looks like the old naming, or is in it, is not reported back to whoever just chose it,
# also when its file name differs from it.
for chosen in 0.1.0-preview.green 0.1.0-preview.gabcdef12 0.1.0-preview.gabcdef12+test1; do
  rm -f "$scratch"/feed/*-preview.gabcdef12.nupkg
  log="$(pack "$chosen")"
  [[ "$log" != *warning* ]] || fail "said to delete the packages it had just packed as $chosen: $log"
done
[[ -f "$scratch/feed/AdamE.Firestore.Peerless.0.1.0-preview.gabcdef12.nupkg" ]] || fail "the stand-in kept the build metadata in the file name"
rm "$scratch"/feed/*-preview.gabcdef12.nupkg
old="$scratch/feed/AdamE.Firestore.Peerless.Android.0.1.0-preview.gabc12345.nupkg"
other="$scratch/feed/AdamE.Firestore.Peerless.Tools.0.1.0-preview.gabc12345.nupkg"
touch "$old" "$other" "$scratch/feed/AdamE.Firestore.Peerless.Android.0.1.0-preview.3.nupkg"
log="$(pack 0.1.0-local.2)"
[[ "$log" == *warning* && "$log" == *"$old"* ]] || fail "did not name $old: $log"
[[ "$log" != *preview.3.nupkg* ]] || fail "called a public preview old: $log"
[[ "$log" != *preview.green* ]] || fail "called an explicit version old: $log"
[[ "$log" != *"$other"* ]] || fail "called a package that is not one of Peerless's old: $log"
[[ -f "$scratch/feed/AdamE.Firestore.Peerless.iOS.0.1.0-local.2.nupkg" ]] || fail "the warning stopped the pack"
# The old packages outrank local builds and public previews, not whatever was packed: 1.0.0 outranks them.
warning="$(pack 1.0.0 | grep -A1 'warning:')"
[[ "$warning" == *"0.1.0-local.*"* && "$warning" == *"0.1.0-preview.N"* ]] || fail "did not say what the old packages outrank: $warning"
[[ "$warning" != *1.0.0* ]] || fail "said the old packages outrank 1.0.0: $warning"
echo "test-local-version: passed"
