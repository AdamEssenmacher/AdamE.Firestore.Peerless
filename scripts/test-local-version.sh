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
old="$scratch/feed/AdamE.Firestore.Peerless.Android.0.1.0-preview.gabc12345.nupkg"
touch "$old" "$scratch/feed/AdamE.Firestore.Peerless.Android.0.1.0-preview.3.nupkg"
log="$(pack 0.1.0-local.2)"
[[ "$log" == *warning* && "$log" == *"$old"* ]] || fail "did not name $old: $log"
[[ "$log" != *preview.3.nupkg* ]] || fail "called a public preview old: $log"
[[ -f "$scratch/feed/AdamE.Firestore.Peerless.iOS.0.1.0-local.2.nupkg" ]] || fail "the warning stopped the pack"
echo "test-local-version: passed"
