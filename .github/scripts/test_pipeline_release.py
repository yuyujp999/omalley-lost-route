"""Offline regression checks for package identity and release publication gates."""
import hashlib
import importlib.util
import io
import json
import os
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest
from unittest.mock import patch
import zipfile

sys.path.insert(0, str(Path(__file__).resolve().parent))
spec = importlib.util.spec_from_file_location('package_build', Path(__file__).with_name('package-unity-build.py'))
module = importlib.util.module_from_spec(spec)
spec.loader.exec_module(module)


class PipelineReleaseTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)
        self.folder = self.root / 'current-build'
        self.folder.mkdir()
        self.sha = 'a' * 40
        self.tag = 'v1.0.2-beta.1'
        self.env = {
            'RUNNER_TEMP': str(self.root), 'GITHUB_RUN_ID': '123',
            'GITHUB_REPOSITORY': 'yuyujp999/omalley-lost-route',
            'GH_REPO': 'yuyujp999/omalley-lost-route',
            'GITHUB_EVENT_NAME': 'push', 'GITHUB_REF_TYPE': 'tag',
            'GITHUB_REF_NAME': self.tag, 'ENABLE_RELEASE_PUBLICATION': 'true',
            'VERIFIED_BUILD_SHA': self.sha, 'VERIFIED_BUILD_NUMBER': '7',
            'GITHUB_STEP_SUMMARY': str(self.root / 'summary.md'),
        }
        self.package = self.folder / 'omalley-windows-x64.zip'
        with zipfile.ZipFile(self.package, 'w') as archive:
            for name in ['Player.exe', 'UnityPlayer.dll', 'Player_Data/globalgamemanagers']:
                archive.writestr(name, b'fixture, not a real game')
        self.digest = hashlib.sha256(self.package.read_bytes()).hexdigest()
        (self.folder / (self.package.name + '.sha256')).write_text(
            f'{self.digest}  {self.package.name}\n', encoding='ascii')
        self.manifest = {
            'source_commit': self.sha, 'unity_build': 7, 'unity_version': '6000.6.2f1',
            'workflow_run_id': '123', 'run_url': 'https://example.invalid/run/123',
            'sha256': self.digest,
            'tests': {'editmode_passed': 21, 'editmode_failed': 0,
                      'playmode_passed': 0, 'playmode_failed': 0},
        }
        self.save_manifest()

    def save_manifest(self):
        (self.folder / 'provenance.json').write_text(json.dumps(self.manifest), encoding='utf-8')

    def fake_release(self, *args):
        if args[0] == 'api':
            return json.dumps({'object': {'type': 'commit', 'sha': self.sha}})
        if args[:2] == ('release', 'view'):
            return json.dumps({'url': 'https://example.invalid/release', 'isDraft': False,
                               'isPrerelease': True, 'assets': [{'name': n} for n in
                                [self.package.name, self.package.name + '.sha256', 'provenance.json']]})
        return ''

    def publish(self):
        with patch.dict(os.environ, self.env), patch.object(module.subprocess, 'check_output', return_value=self.sha), \
                patch.object(module, 'release_command', side_effect=self.fake_release) as gh:
            module.publish_verified()
            return gh.call_args_list

    def test_verified_artifact_publishes_without_unity(self):
        with patch.object(module, 'request', side_effect=AssertionError('Unity forbidden')), \
                patch.object(module, 'download_artifact', side_effect=AssertionError('Download forbidden')):
            calls = self.publish()
        creation = next(c.args for c in calls if c.args[:2] == ('release', 'create'))
        self.assertIn('--verify-tag', creation)
        self.assertIn('--draft', creation)
        self.assertIn('--prerelease', creation)
        self.assertIn('--latest=false', creation)
        self.assertTrue((self.root / 'summary.md').exists())

    def test_wrong_commit_and_other_run_rejected(self):
        for field, value in [('source_commit', 'b' * 40), ('workflow_run_id', 'other')]:
            with self.subTest(field=field):
                original = self.manifest[field]
                self.manifest[field] = value
                self.save_manifest()
                with self.assertRaises(SystemExit):
                    self.publish()
                self.manifest[field] = original

    def test_tampered_package_rejected(self):
        with self.package.open('ab') as stream:
            stream.write(b'tampered')
        with self.assertRaises(ValueError):
            self.publish()

    def test_failed_or_missing_tests_rejected(self):
        for passed, failed in [(0, 0), (21, 1)]:
            self.manifest['tests'].update(editmode_passed=passed, editmode_failed=failed)
            self.save_manifest()
            with self.assertRaises(SystemExit):
                self.publish()

    def test_stable_manual_and_disabled_publication_rejected(self):
        for field, value in [('GITHUB_REF_NAME', 'v1.0.2'),
                             ('GITHUB_EVENT_NAME', 'workflow_dispatch'),
                             ('ENABLE_RELEASE_PUBLICATION', 'false')]:
            with self.subTest(field=field):
                original = self.env[field]
                self.env[field] = value
                with self.assertRaises(SystemExit):
                    self.publish()
                self.env[field] = original

    def test_moved_remote_tag_rejected(self):
        with patch.dict(os.environ, self.env), patch.object(module.subprocess, 'check_output', return_value=self.sha), \
                patch.object(module, 'release_command', return_value=json.dumps(
                    {'object': {'type': 'commit', 'sha': 'b' * 40}})) as gh:
            with self.assertRaises(SystemExit):
                module.publish_verified()
            self.assertEqual(gh.call_count, 1)

    def test_existing_release_failure_never_edits_release(self):
        def command(*args):
            if args[:2] == ('release', 'create'):
                raise subprocess.CalledProcessError(1, ['gh', 'release', 'create'])
            return self.fake_release(*args)
        with patch.dict(os.environ, self.env), patch.object(module.subprocess, 'check_output', return_value=self.sha), \
                patch.object(module, 'release_command', side_effect=command) as gh:
            with self.assertRaises(subprocess.CalledProcessError):
                module.publish_verified()
            self.assertFalse(any(c.args[:2] == ('release', 'edit') for c in gh.call_args_list))

    def test_packaging_strips_development_backup_and_records_tests(self):
        content = io.BytesIO()
        with zipfile.ZipFile(content, 'w') as archive:
            for name in ['Player.exe', 'UnityPlayer.dll', 'Player_Data/globalgamemanagers',
                         'Player_BackUpThisFolder_ButDontShipItWithYourGame/debug']:
                archive.writestr(name, b'fixture')
        build = {'buildStatus': 'success', 'lastBuiltRevision': self.sha,
                 'testResults': {'unit_test_editmode': {'passed': 21, 'failed': 0}},
                 'links': {'download_primary': {'href': 'https://example.invalid/build'}}}
        (self.root / 'unity-build-result.json').write_text(
            json.dumps({'build': 7, 'sha': self.sha}), encoding='utf-8')
        with patch.dict(os.environ, self.env), patch.object(sys, 'argv', ['package-unity-build.py']), \
                patch.object(module, 'request', return_value=build), \
                patch.object(module, 'download_artifact', return_value=content.getvalue()):
            module.main()
        with zipfile.ZipFile(self.package) as archive:
            self.assertEqual(len(archive.namelist()), 3)
        manifest = json.loads((self.folder / 'provenance.json').read_text(encoding='utf-8'))
        self.assertEqual(manifest['source_commit'], self.sha)
        self.assertEqual(manifest['tests']['editmode_passed'], 21)
        self.assertEqual(manifest['tests']['playmode_passed'], 0)
        module.verify_distribution(self.package, manifest['sha256'])


if __name__ == '__main__':
    unittest.main()
