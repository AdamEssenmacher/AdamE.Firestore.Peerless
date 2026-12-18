"""Prove an unreviewed rename fails the normal Release build outside the working tree."""
from pathlib import Path
import shutil
import subprocess
import tempfile

ROOT = Path(__file__).resolve().parents[1]
CORE = Path("src/AdamE.Firestore.Peerless")


def check(work):
    # The analyzer discovers these files by convention. Never silently opt out
    # of checks or nullability tracking by dropping the baseline files.
    for suffix in ("", ".Android", ".iOS"):
        directory = ROOT / CORE.with_name(CORE.name + suffix)
        if not (directory / "PublicAPI.Unshipped.txt").is_file():
            raise SystemExit(f"Missing unshipped API baseline in {directory}")
        if "#nullable enable" not in (directory / "PublicAPI.Shipped.txt").read_text().splitlines():
            raise SystemExit(f"Missing nullable API marker in {directory}")

    for name in ("Directory.Build.props", "Directory.Packages.props", "global.json"):
        shutil.copy2(ROOT / name, work)
    project = work / CORE
    shutil.copytree(ROOT / CORE, project, ignore=shutil.ignore_patterns("bin", "obj"))
    shutil.copy2(ROOT / "src/Directory.Build.targets", project.parent)

    # Use a probe instead of depending on any particular member of the real API.
    source = project / "ApiProbe.cs"
    source.write_text("""namespace AdamE.Firestore.Peerless;
/// <summary>Temporary public API regression probe.</summary>
public static class ApiProbe
{
    /// <summary>A method to rename.</summary>
    public static void Before() {}
}
""")
    with (project / "PublicAPI.Unshipped.txt").open("a") as baseline:
        baseline.write("\nAdamE.Firestore.Peerless.ApiProbe\n"
                       "static AdamE.Firestore.Peerless.ApiProbe.Before() -> void\n")

    build = ["dotnet", "build", CORE, "-c", "Release", "-m:1"]
    subprocess.run(build, cwd=work, check=True)
    source.write_text(source.read_text().replace("Before()", "After()"))
    result = subprocess.run([*build, "--no-restore", "--no-incremental"], cwd=work,
                            stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True)
    for rule, name in (("RS0016", "ApiProbe.After"), ("RS0017", "ApiProbe.Before")):
        if result.returncode == 0 or not any(rule in line and name in line for line in result.stdout.splitlines()):
            raise SystemExit(f"Expected {rule} for {name} after an unreviewed rename.\n{result.stdout}")
    print("Public API gate caught the added signature (RS0016) and the removed signature (RS0017).")


if __name__ == "__main__":
    with tempfile.TemporaryDirectory(prefix="peerless-api-") as directory:
        check(Path(directory))
