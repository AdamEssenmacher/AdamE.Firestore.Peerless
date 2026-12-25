"""Synthetic GitHub responses, without GitHub credentials."""
import unittest
from unittest.mock import patch
from release_preflight import checks, ENV, OWNER


class Preflight(unittest.TestCase):
    def setUp(self):
        self.rule = {"type": "required_reviewers", "prevent_self_review": False,
                     "reviewers": [{"type": "User", "reviewer": {"login": OWNER}}]}
        environment = {"can_admins_bypass": False, "protection_rules": [self.rule],
                       "deployment_branch_policy": {"protected_branches": False, "custom_branch_policies": True}}
        self.policy = {"total_count": 1, "branch_policies": [{"type": "branch", "name": "main"}]}
        self.forks = {"approval_policy": "all_external_contributors"}
        self.variables = {"total_count": 1, "variables": [{"name": "NUGET_USER", "value": "fixture"}]}
        self.data = {"actions/permissions/fork-pr-contributor-approval": self.forks,
                     "actions/runners?per_page=1": {"total_count": 0, "runners": []},
                     ENV: environment, ENV + "/deployment-branch-policies": self.policy,
                     ENV + "/variables?per_page=30&page=1": self.variables, "branches/main": {"protected": True},
                     "private-vulnerability-reporting": {"enabled": True}}

        self.page = "rulesets?includes_parents=false&per_page=100&page="
        self.data[self.page + "1"] = []
        for i, (target, pattern, rules) in enumerate([
            ("branch", "refs/heads/main", ["pull_request", "non_fast_forward", "deletion"]),
            ("tag", "refs/tags/v*", ["update", "deletion"]),
        ], 1):
            summary = {"id": i, "target": target, "enforcement": "active"}
            self.data[self.page + "1"].append(summary)
            self.data[f"rulesets/{i}"] = {
                **summary, "bypass_actors": [],
                "conditions": {"ref_name": {"include": [pattern], "exclude": []}},
                "rules": [{"type": rule} for rule in rules]}

    def test_protected_flag_does_not_prove_release_controls(self):
        self.data[self.page + "1"].clear()
        self.assertEqual(2, len(self.failures()))

    def test_each_rule_is_required(self):
        for i in (1, 2):
            rules = self.data[f"rulesets/{i}"]["rules"]
            for rule in rules.copy():
                with self.subTest(i=i, rule=rule):
                    rules.remove(rule)
                    self.assertEqual(1, len(self.failures()))
                    rules.append(rule)

    def test_rule_scope_and_bypass(self):
        for change in [
            {"bypass_actors": [{"actor_type": "DeployKey"}]},
            {"enforcement": "disabled"}, {"target": "branch"},
            {"conditions": {"ref_name": {"include": ["refs/tags/v*"], "exclude": ["refs/tags/v1*"]}}},
            {"conditions": {"ref_name": {"include": ["refs/tags/v1*"], "exclude": []}}},
        ]:
            with self.subTest(change=change):
                with patch.dict(self.data["rulesets/2"], change):
                    self.assertEqual(["Version tags block updates and deletion"], self.failures())
        del self.data["rulesets/1"]["bypass_actors"]
        self.assertEqual(1, len(self.failures()))

    def test_rulesets_on_next_page(self):
        self.data[self.page + "2"] = self.data[self.page + "1"]
        self.data[self.page + "1"] = [{"target": "branch", "enforcement": "disabled"}] * 100
        self.assertEqual([], self.failures())

    def failures(self):
        return [label for label, passed in checks(self.data.__getitem__) if not passed]

    def test_expected_configuration(self):
        self.assertEqual([], self.failures())

    def test_environment_variable_on_next_page(self):
        self.data[ENV + "/variables?per_page=30&page=1"] = {
            "total_count": 31, "variables": [{"name": f"OTHER_{i}"} for i in range(30)]}
        self.variables["total_count"] = 31
        self.data[ENV + "/variables?per_page=30&page=2"] = self.variables
        self.assertEqual([], self.failures())
        self.variables["variables"][0]["value"] = " "
        self.assertEqual(["Preview environment defines NUGET_USER"], self.failures())

    def test_missing_variable_on_full_final_page(self):
        self.variables.update(total_count=30, variables=[{"name": f"OTHER_{i}"} for i in range(30)])
        self.assertEqual(["Preview environment defines NUGET_USER"], self.failures())

    def test_wrong_ref_or_extra_rules(self):
        for kind, name, count in [("branch", "*", 1), ("tag", "main", 1), ("branch", "main", 2)]:
            with self.subTest(kind=kind, name=name, count=count):
                self.policy.update(total_count=count, branch_policies=[{"name": name, "type": kind}])
                self.assertEqual(["Only the main branch can deploy a preview"], self.failures())
        self.data[ENV]["deployment_branch_policy"] = None
        self.assertEqual(1, len(self.failures()))

    def test_no_runner_even_when_offline(self):
        for count, runners in [(1, [{"status": "offline"}]), (1, []), (False, []),
                               (0, [{"status": "online"}])]:
            with self.subTest(count=count, runners=runners):
                self.data["actions/runners?per_page=1"] = {"total_count": count, "runners": runners}
                self.assertEqual(["No repository self-hosted runners"], self.failures())

    def test_private_vulnerability_reporting_must_be_on(self):
        for enabled in (False, None, "true", 1):
            with self.subTest(enabled=enabled):
                self.data["private-vulnerability-reporting"] = {"enabled": enabled}
                self.assertEqual(["Private vulnerability reporting is enabled"], self.failures())

    def test_review_and_source_gates(self):
        for key, value in [("can_admins_bypass", True), ("protection_rules", [])]:
            with self.subTest(key=key), patch.dict(self.data[ENV], {key: value}):
                self.assertEqual(1, len(self.failures()))
        self.rule["prevent_self_review"] = True
        self.assertEqual(1, len(self.failures()))
        self.rule["prevent_self_review"] = False
        self.rule["reviewers"].append({"type": "User", "reviewer": {"login": "extra"}})
        self.assertEqual(1, len(self.failures()))
        self.forks["approval_policy"] = "first_time_contributors"
        self.data["branches/main"]["protected"] = False
        self.variables["variables"][0]["value"] = " "
        self.assertEqual(4, len(self.failures()))


if __name__ == "__main__":
    unittest.main()
