"""Synthetic GitHub responses, without GitHub credentials."""
import copy
import unittest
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
                     "environments/peerless-mini": copy.deepcopy(environment),
                     ENV: environment, ENV + "/deployment-branch-policies": self.policy,
                     ENV + "/variables?per_page=30&page=1": self.variables, "branches/main": {"protected": True}}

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

    def test_review_and_source_gates(self):
        for path in [ENV, "environments/peerless-mini"]:
            for key, value in [("can_admins_bypass", True), ("protection_rules", [])]:
                with self.subTest(path=path, key=key):
                    old = self.data[path][key]
                    self.data[path][key] = value
                    self.assertEqual(1, len(self.failures()))
                    self.data[path][key] = old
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
