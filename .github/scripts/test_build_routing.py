"""Offline regression tests for branch routing and exact-revision build checks."""
import importlib.util
import contextlib
import io
import os
from pathlib import Path
import runpy
import shutil
import sys
import tempfile
import unittest
from unittest.mock import patch

SCRIPTS = Path(__file__).resolve().parent
sys.path.insert(0, str(SCRIPTS))
spec = importlib.util.spec_from_file_location('build_runner', SCRIPTS / 'run-unity-tests.py')
runner = importlib.util.module_from_spec(spec)
spec.loader.exec_module(runner)


class BuildRoutingTests(unittest.TestCase):
    sha = 'a' * 40

    def result(self):
        return {'buildStatus': 'success', 'lastBuiltRevision': self.sha,
                'testResults': {'unit_test_editmode': {'passed': 24, 'failed': 0}}}

    def test_requests_the_selected_branch_and_exact_sha(self):
        for ref, branch in [('refs/heads/main', 'main'), ('refs/heads/develop', 'develop'),
                            ('refs/heads/multimedia', 'multimedia'), ('refs/tags/v1.0.3-beta.1', 'develop')]:
            with self.subTest(ref=ref), tempfile.TemporaryDirectory() as folder:
                env = {'GITHUB_REF': ref, 'BUILD_COMMIT': self.sha, 'RUNNER_TEMP': folder,
                       'UNITY_SERVICE_ACCOUNT_KEY_ID': 'offline-fixture',
                       'UNITY_SERVICE_ACCOUNT_SECRET_KEY': 'offline-fixture'}
                with patch.dict(os.environ, env, clear=True), patch.object(
                        runner, 'request', side_effect=[[], {'build': 8}, self.result()]) as api:
                    with contextlib.redirect_stdout(io.StringIO()):
                        runner.main()
                self.assertEqual({'branch': branch, 'commit': self.sha, 'clean': False},
                                 api.call_args_list[1].args[1])

    def test_missing_credentials_fail_without_requesting_a_build(self):
        with patch.dict(os.environ, {'GITHUB_REF': 'refs/heads/main', 'BUILD_COMMIT': self.sha}, clear=True), \
                patch.object(runner, 'request') as api, self.assertRaisesRegex(SystemExit, 'Missing repository secret'):
            runner.main()
        api.assert_not_called()

    def test_another_active_build_is_not_duplicated(self):
        env = {'GITHUB_REF': 'refs/heads/main', 'BUILD_COMMIT': self.sha,
               'UNITY_SERVICE_ACCOUNT_KEY_ID': 'offline-fixture',
               'UNITY_SERVICE_ACCOUNT_SECRET_KEY': 'offline-fixture'}
        with patch.dict(os.environ, env, clear=True), patch.object(
                runner, 'request', return_value=[{'buildStatus': 'started'}]) as api, \
                self.assertRaisesRegex(SystemExit, 'active'):
            runner.main()
        self.assertEqual(1, api.call_count)

    def test_wrong_revision_is_rejected(self):
        result = self.result()
        result['lastBuiltRevision'] = 'b' * 40
        with self.assertRaisesRegex(ValueError, 'different'):
            runner.validate(result, self.sha)

    def test_failing_or_missing_tests_are_rejected(self):
        for tests in [{}, {'unit_test_editmode': {'passed': 23, 'failed': 1}}]:
            with self.subTest(tests=tests):
                result = self.result()
                result['testResults'] = tests
                with self.assertRaises(ValueError):
                    runner.validate(result, self.sha)

    def test_prepare_accepts_supported_refs_and_rejects_other_refs(self):
        with tempfile.TemporaryDirectory() as folder:
            root = Path(folder)
            script = root / '.github/scripts/prepare-unity-build.py'
            script.parent.mkdir(parents=True)
            shutil.copyfile(SCRIPTS / 'prepare-unity-build.py', script)
            settings = root / 'OmalleyLostRoute/ProjectSettings'
            settings.mkdir(parents=True)
            (settings / 'ProjectVersion.txt').write_text('m_EditorVersion: 6000.6.2f1\n')
            (root / 'OmalleyLostRoute/Assets').mkdir()
            for ref in ['refs/heads/main', 'refs/heads/develop', 'refs/heads/multimedia', 'refs/tags/v1.0.3-beta.1']:
                with self.subTest(ref=ref), patch.dict(os.environ, {'BUILD_COMMIT': self.sha, 'GITHUB_REF': ref}), \
                        patch('subprocess.check_output', return_value=self.sha):
                    runpy.run_path(str(script))
            with patch.dict(os.environ, {'BUILD_COMMIT': self.sha, 'GITHUB_REF': 'refs/heads/untrusted'}), \
                    self.assertRaises(SystemExit):
                runpy.run_path(str(script))


if __name__ == '__main__':
    unittest.main()
