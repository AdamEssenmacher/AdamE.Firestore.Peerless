"""Read-only maintainer check of repository-side Peerless preview prerequisites."""
import json
import subprocess
import sys

OWNER = "AdamEssenmacher"
REPO = f"repos/{OWNER}/AdamE.Firestore.Peerless"
ENV = "environments/nuget-preview"


def get(path):
    return json.loads(subprocess.check_output(["gh", "api", "--method", "GET", f"{REPO}/{path}"]))


def owner_gate(environment):
    rules = [r for r in environment["protection_rules"] if r["type"] == "required_reviewers"]
    return (environment.get("can_admins_bypass") is False and len(rules) == 1
            and rules[0].get("prevent_self_review") is False
            and [(r["type"], r["reviewer"].get("login")) for r in rules[0]["reviewers"]]
            == [("User", OWNER)])


def protections(read):
    """Recognize the repository's explicit, bypass-free main and version-tag rules."""
    required = {
        "branch": ("refs/heads/main", {"pull_request", "non_fast_forward", "deletion"}),
        "tag": ("refs/tags/v*", {"update", "deletion"}),
    }
    page = 1
    while True:
        summaries = read(f"rulesets?includes_parents=false&per_page=100&page={page}")
        for summary in summaries:
            target = summary["target"]
            if target not in required or summary["enforcement"] != "active":
                continue
            detail = read(f"rulesets/{int(summary['id'])}")
            if (detail["target"] != target or detail["enforcement"] != "active"
                    or detail.get("bypass_actors") != []):
                continue
            ref, missing = required[target]
            scope = detail["conditions"]["ref_name"]
            if ref in scope["include"] and scope["exclude"] == []:
                missing.difference_update(rule["type"] for rule in detail["rules"])
        if len(summaries) < 100:
            break
        page += 1
    return {target: not missing for target, (_, missing) in required.items()}


def checks(read=get):
    forks = read("actions/permissions/fork-pr-contributor-approval")
    yield "Fork approvals for all external contributors", forks["approval_policy"] == "all_external_contributors"
    inventory = read("actions/runners?per_page=1")
    yield "No repository self-hosted runners", (
        type(inventory["total_count"]) is int and inventory["total_count"] == 0
        and inventory["runners"] == [])
    preview = read(ENV)
    yield "Preview requires owner review without admin bypass", owner_gate(preview)
    custom = preview.get("deployment_branch_policy")
    only_main = False
    if custom == {"protected_branches": False, "custom_branch_policies": True}:
        policies = read(ENV + "/deployment-branch-policies")
        only_main = (policies["total_count"] == 1 and
                     [(p["type"], p["name"]) for p in policies["branch_policies"]] == [("branch", "main")])
    yield "Only the main branch can deploy a preview", only_main
    rules = protections(read)
    yield "Main requires pull requests and blocks deletion and force pushes", (
        rules["branch"] and read("branches/main")["protected"] is True)
    yield "Version tags block updates and deletion", rules["tag"]
    # Inspect environment variables only. A similarly named repo variable would not prove setup here.
    page = 1
    seen = 0
    while True:
        response = read(ENV + f"/variables?per_page=30&page={page}")
        variables = response["variables"]
        found = any(v["name"] == "NUGET_USER" and v["value"].strip() for v in variables)
        seen += len(variables)
        if found or not variables or seen >= response["total_count"]:
            break
        page += 1
    yield "Preview environment defines NUGET_USER", found
    # The runbook sends reporters to a Security tab button that exists only while this is on.
    yield "Private vulnerability reporting is enabled", (
        read("private-vulnerability-reporting")["enabled"] is True)


def main():
    ok = True
    try:
        for name, passed in checks():
            print("PASS" if passed else "BLOCKED", name)
            ok &= passed
    except (OSError, subprocess.CalledProcessError, ValueError, KeyError, TypeError, AttributeError):
        print("Cannot verify GitHub settings. Check gh access and the release runbook.", file=sys.stderr)
        return 2
    print("Manually verify hosted CI history, effective rules, NuGet policy and #93 evidence.")
    return 0 if ok else 1


if __name__ == "__main__":
    sys.exit(main())
