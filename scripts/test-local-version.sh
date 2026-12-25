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
project="$(basename "$2" .csproj)"
touch "$7/$project.${5#-p:Version=}.nupkg"
STUB
chmod +x "$bin/dotnet"
pack() { PATH="$bin:$PATH" NUGET_PACKAGES="$scratch/cache" "$root/scripts/pack-local.sh" "$scratch/feed" "$1" 2>&1; }
log="$(pack 0.1.0-local.1)"
[[ "$log" != *warning* ]] || fail "warned about a feed with nothing old in it: $log"
# An explicit version that only looks like the old naming, or is in it, is not reported back to whoever just chose it.
for chosen in 0.1.0-preview.green 0.1.0-preview.gabcdef12; do
  log="$(pack "$chosen")"
  [[ "$log" != *warning* ]] || fail "said to delete the packages it had just packed as $chosen: $log"
done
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
echo "test-local-version: passed"
