#!/usr/bin/env python3
"""Verify Unity build and ZIP; optionally publish an explicitly enabled tag."""
import hashlib
import json
import os
import pathlib
import re
import subprocess
import sys
import zipfile
from unity_api import PATH, request, download_artifact

TAG = re.compile(r'^v(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)(-beta\.(0|[1-9][0-9]*))?$')


def main():
    publish = sys.argv[1:] == ['--publish']
    if sys.argv[1:] and not publish:
        sys.exit('Invalid arguments')
    tag = os.environ.get('GITHUB_REF_NAME', '')
    if publish:
        if os.environ.get('ENABLE_RELEASE_PUBLICATION') != 'true' or os.environ.get('GITHUB_REF_TYPE') != 'tag' or not TAG.fullmatch(tag):
            sys.exit('Publication disabled or invalid release tag')
        number = int(os.environ['VERIFIED_BUILD_NUMBER'])
        sha = os.environ['VERIFIED_BUILD_SHA'].lower()
        head = subprocess.check_output(['git', 'rev-parse', 'HEAD'], text=True).strip().lower()
        if sha != head:
            sys.exit('Release tag revision differs from verified build')
        refs = subprocess.check_output(
            ['git', 'ls-remote', '--tags', 'origin', f'refs/tags/{tag}', f'refs/tags/{tag}^{{}}'],
            text=True,
        ).splitlines()
        remote = dict(line.split('\t', 1)[::-1] for line in refs)
        remote_sha = remote.get(f'refs/tags/{tag}^{{}}', remote.get(f'refs/tags/{tag}'))
        if remote_sha != sha:
            sys.exit('Remote tag does not point to the verified revision')
    else:
        state = pathlib.Path(os.environ['RUNNER_TEMP']) / 'unity-build-result.json'
        info = json.loads(state.read_text(encoding='utf-8'))
        number, sha = info['build'], info['sha']
    if type(number) is not int or not re.fullmatch(r'[a-f0-9]{40}', sha):
        sys.exit('Invalid verified build metadata')
    build = request(PATH + f'/builds/{number}')
    if str(build.get('buildStatus', '')).lower() not in {'success', 'succeeded'} or str(build.get('lastBuiltRevision', '')).lower() != sha:
        sys.exit('Artifact build status or revision mismatch')
    tests = (build.get('testResults') or {}).get('unit_test_editmode') or {}
    play = (build.get('testResults') or {}).get('unit_test_playmode') or {}
    if type(tests.get('passed')) is not int or tests['passed'] < 1 or tests.get('failed') != 0 or play.get('failed') not in (None, 0) or (play.get('passed') and play.get('failed') != 0):
        sys.exit('Missing or failed test results')
    href = ((build.get('links') or {}).get('download_primary') or {}).get('href')
    if not isinstance(href, str) or not href:
        sys.exit('Primary artifact download endpoint missing')
    content = download_artifact(href)
    output = pathlib.Path(os.environ['RUNNER_TEMP']) / 'omalley-windows-x64.zip'
    output.write_bytes(content)
    with zipfile.ZipFile(output) as archive:
        names = set(archive.namelist())
        if not any(n.lower().endswith('.exe') and '/' not in n for n in names):
            sys.exit('Windows executable missing')
        if 'UnityPlayer.dll' not in names or not any('_Data/globalgamemanagers' in n for n in names):
            sys.exit('Required Unity files missing')
        if archive.testzip() is not None:
            sys.exit('ZIP integrity check failed')
    digest = hashlib.sha256(content).hexdigest()
    checksum = output.with_suffix('.zip.sha256')
    checksum.write_text(f'{digest}  {output.name}\n', encoding='ascii')
    print('Artifact SHA-256:', digest)
    if publish:
        command = ['gh', 'release', 'create', tag, str(output), str(checksum), '--verify-tag', '--generate-notes', '--title', f"O'Malley Lost Route {tag}"]
        if '-beta.' in tag:
            command += ['--prerelease', '--latest=false']
        subprocess.run(command, check=True)
    else:
        print('ZIP verified; publication disabled.')


if __name__ == '__main__':
    main()
