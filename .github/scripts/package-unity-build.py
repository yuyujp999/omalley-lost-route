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



SOURCE_COMMIT = '2b5e81c86f703702f1373ed40ee8def58b9a8800'
SOURCE_TAG = 'v1.0.0'
SOURCE_ASSET = 'OMalley-Lost-Route-v1.0.0-Windows-x64.zip'
SOURCE_DIGEST = '57f810b1acce589f9acb0e9da54df4be86e77af27d516da9a11c3e51c6ae5e81'


def verify_distribution(path, expected_digest=None):
    with path.open('rb') as stream:
        digest = hashlib.file_digest(stream, 'sha256').hexdigest()
    if digest != (SOURCE_DIGEST if expected_digest is None else expected_digest):
        raise ValueError('Package SHA-256 differs from the verified distribution')
    with zipfile.ZipFile(path) as archive:
        names = archive.namelist()
        if any(chr(92) in n or pathlib.PurePosixPath(n).is_absolute() or
               '..' in pathlib.PurePosixPath(n).parts or ':' in n for n in names):
            raise ValueError('Unsafe ZIP path')
        if len(names) != len(set(names)):
            raise ValueError('Duplicate ZIP entries')
        if not any(n.lower().endswith('.exe') and '/' not in n for n in names):
            raise ValueError('Player executable missing')
        if 'UnityPlayer.dll' not in names or not any(n.endswith('_Data/globalgamemanagers') for n in names):
            raise ValueError('Required Unity player files missing')
        if any('BackUpThisFolder_ButDontShipItWithYourGame' in n for n in names):
            raise ValueError('Development backup must not be distributed')
        if archive.testzip() is not None:
            raise ValueError('ZIP CRC verification failed')
    return digest


def release_command(*args):
    return subprocess.check_output(['gh', *args], text=True).strip()


def publish_verified():
    """Publish only the artifact transferred from the successful build job."""
    tag = os.environ.get('GITHUB_REF_NAME', '')
    sha = os.environ.get('VERIFIED_BUILD_SHA', '')
    if (os.environ.get('ENABLE_RELEASE_PUBLICATION') != 'true' or
            os.environ.get('GITHUB_EVENT_NAME') != 'push' or
            os.environ.get('GITHUB_REF_TYPE') != 'tag' or
            not TAG.fullmatch(tag) or '-beta.' not in tag):
        sys.exit('Publication requires an explicitly enabled Beta tag push')
    repository = os.environ['GH_REPO']
    if repository != 'yuyujp999/omalley-lost-route':
        sys.exit('Unexpected release repository')
    head = subprocess.check_output(['git', 'rev-parse', 'HEAD'], text=True).strip()
    if not re.fullmatch(r'[a-f0-9]{40}', sha) or sha != head:
        sys.exit('Checked-out revision differs from the verified build')
    # Use authenticated GitHub API: checkout intentionally keeps no Git credentials.
    ref = json.loads(release_command('api', f'repos/{repository}/git/ref/tags/{tag}'))['object']
    for _ in range(5):
        if ref['type'] != 'tag':
            break
        ref = json.loads(release_command('api', f"repos/{repository}/git/tags/{ref['sha']}"))['object']
    if ref['type'] != 'commit' or ref['sha'] != sha:
        sys.exit('Remote tag differs from the verified build')
    output = pathlib.Path(os.environ['RUNNER_TEMP']) / 'current-build'
    manifest = json.loads((output / 'provenance.json').read_text(encoding='utf-8'))
    if (manifest['source_commit'] != sha or
            manifest['unity_build'] != int(os.environ['VERIFIED_BUILD_NUMBER']) or
            manifest['workflow_run_id'] != os.environ['GITHUB_RUN_ID'] or
            manifest['unity_version'] != '6000.6.2f1'):
        sys.exit('Artifact provenance differs from this workflow build')
    tests = manifest['tests']
    if (type(tests['editmode_passed']) is not int or tests['editmode_passed'] < 1 or
            tests['editmode_failed'] != 0 or tests['playmode_failed'] not in (None, 0)):
        sys.exit('Artifact has no successful test evidence')
    package = output / 'omalley-windows-x64.zip'
    digest = verify_distribution(package, manifest['sha256'])
    checksum = output / 'omalley-windows-x64.zip.sha256'
    if checksum.read_text(encoding='ascii').split() != [digest, package.name]:
        sys.exit('Checksum metadata mismatch')
    # gh create refuses existing Releases; never edit one unless this call created it.
    notes = output / 'release-notes.md'
    notes.write_text(
        f"# {tag}\n\n"
        f"- Commit: {sha}.\n- Unity 6000.6.2f1; Windows x64.\n"
        f"- Unity Build Automation #{manifest['unity_build']}; build nuevo o recuperado de la revision exacta.\n"
        f"- EditMode: {tests['editmode_passed']} aprobadas, 0 fallos.\n"
        f"- PlayMode aprobadas: {tests['playmode_passed']}; cero indica que no se ejecutaron.\n"
        f"- SHA-256: {digest}.\n- Ejecucion: {manifest['run_url']}.\n"
        "- Paquete de preproduccion revalidado antes de publicar.\n"
        "- Canal Beta; no sustituye la ultima Stable.\n\n## Cambios\n",
        encoding='utf-8')
    release_command('release', 'create', tag, '--repo', repository, '--verify-tag',
                    '--draft', '--prerelease', '--latest=false', '--generate-notes',
                    '--title', "O'Malley Lost Route " + tag, '--notes-file', str(notes),
                    str(package), str(checksum), str(output / 'provenance.json'))
    release_command('release', 'edit', tag, '--repo', repository,
                    '--draft=false', '--prerelease', '--latest=false')
    result = json.loads(release_command('release', 'view', tag, '--repo', repository,
                                       '--json', 'url,isDraft,isPrerelease,assets'))
    required = {package.name, checksum.name, 'provenance.json'}
    if result['isDraft'] or not result['isPrerelease'] or not required.issubset({a['name'] for a in result['assets']}):
        sys.exit('Published release verification failed')
    with open(os.environ['GITHUB_STEP_SUMMARY'], 'a', encoding='utf-8') as summary:
        summary.write(f"Beta publicada: {result['url']}\n\nCommit: {sha}\n\nSHA-256: {digest}\n")
    print(json.dumps(result))


def reuse_release(publish=False):
    if os.environ.get('UNITY_BUILDS_ENABLED') != 'false':
        sys.exit('Reuse requires UNITY_BUILDS_ENABLED=false')
    repository = os.environ['GH_REPO']
    if repository != 'yuyujp999/omalley-lost-route':
        sys.exit('Unexpected artifact repository')
    output = pathlib.Path(os.environ['RUNNER_TEMP']) / 'preproduction'
    output.mkdir(exist_ok=True)
    package = output / SOURCE_ASSET
    if not publish:
        tag = json.loads(release_command('api', f'repos/{repository}/git/ref/tags/{SOURCE_TAG}'))
        if tag['object']['type'] != 'commit' or tag['object']['sha'] != SOURCE_COMMIT:
            sys.exit('Source tag changed')
        release_command('release', 'download', SOURCE_TAG, '--repo', repository,
                        '--pattern', SOURCE_ASSET, '--pattern', SOURCE_ASSET + '.sha256',
                        '--dir', str(output))
        checksum = (output / (SOURCE_ASSET + '.sha256')).read_text(encoding='ascii').split()
        if checksum != [SOURCE_DIGEST, SOURCE_ASSET]:
            sys.exit('Published checksum mismatch')
    verify_distribution(package)
    checksum = (output / (SOURCE_ASSET + '.sha256')).read_text(encoding='ascii').split()
    if checksum != [SOURCE_DIGEST, SOURCE_ASSET]:
        sys.exit('Checksum metadata mismatch')
    manifest = {
        'unity_build': 6, 'unity_version': '6000.6.2f1',
        'source_commit': SOURCE_COMMIT, 'source_release': SOURCE_TAG,
        'asset': SOURCE_ASSET, 'sha256': SOURCE_DIGEST,
        'workflow_commit': os.environ.get('GITHUB_SHA'),
        'run_url': f"https://github.com/{repository}/actions/runs/{os.environ.get('GITHUB_RUN_ID')}",
        'validation': 'SHA-256, ZIP CRC, Unity player files and safe paths',
        'compilation': 'Existing build reused; no Unity build or game tests executed in this run'
    }
    (output / 'provenance.json').write_text(json.dumps(manifest, indent=2) + '\n', encoding='utf-8')
    if not publish:
        print(json.dumps(manifest))
        return
    tag = os.environ.get('RELEASE_TAG', '')
    # This path only redistributes an existing binary: it cannot claim a new stable game build.
    if os.environ.get('ENABLE_RELEASE_PUBLICATION') != 'true' or not re.fullmatch(r'v1\.0\.1-beta\.(0|[1-9][0-9]*)', tag):
        sys.exit('Explicit authorization and a v1.0.1-beta.N tag are required')
    existing = json.loads(release_command('api', f'repos/{repository}/releases?per_page=100'))
    if any(item['tag_name'] == tag for item in existing):
        sys.exit('Release already exists; refusing to modify it')
    refs = json.loads(release_command('api', f'repos/{repository}/git/matching-refs/tags/{tag}'))
    if any(item['ref'] == 'refs/tags/' + tag for item in refs):
        sys.exit('Tag already exists; refusing to reuse or move it')
    notes = output / 'release-notes.md'
    notes.write_text(
        f"# {tag}: validacion del despliegue automatizado\n\n"
        f"Redistribucion del mismo videojuego de {SOURCE_TAG}; no incorpora cambios funcionales.\n"
        f"- Unity Cloud Build #6; Unity 6000.6.2f1; Windows x64.\n"
        f"- Commit del videojuego: {SOURCE_COMMIT}.\n"
        f"- SHA-256: {SOURCE_DIGEST}.\n"
        "- Pruebas historicas: 21 EditMode aprobadas; ninguna PlayMode ejecutada. No se repiten aqui.\n"
        "- Esta ejecucion verifica paquete y publica mediante GitHub Actions, sin compilar.\n"
        f"- Ejecucion: {manifest['run_url']}.\n"
        "- v1.0.0 permanece intacta. Canal Beta; no sustituye la ultima version Stable.\n",
        encoding='utf-8')
    release_command('release', 'create', tag, '--repo', repository, '--target', SOURCE_COMMIT,
                    '--draft', '--prerelease', '--latest=false', '--title', "O'Malley Lost Route " + tag,
                    '--notes-file', str(notes), str(package), str(output / (SOURCE_ASSET + '.sha256')),
                    str(output / 'provenance.json'))
    release_command('release', 'edit', tag, '--repo', repository, '--draft=false', '--prerelease', '--latest=false')
    result = json.loads(release_command('release', 'view', tag, '--repo', repository,
                                       '--json', 'url,isDraft,isPrerelease,assets'))
    if result['isDraft'] or not result['isPrerelease'] or SOURCE_ASSET not in [a['name'] for a in result['assets']]:
        sys.exit('Published release verification failed')
    print(json.dumps(result))
    with open(os.environ['GITHUB_STEP_SUMMARY'], 'a', encoding='utf-8') as summary:
        summary.write(f"Release automatizada: {result['url']}\n\nSHA-256: {SOURCE_DIGEST}\n")



def test_distribution_guards():
    import tempfile
    from unittest.mock import patch
    cases = [
        ('complete', [], True),
        ('parent traversal', ['../escape'], False),
        ('backslash', [chr(92) + 'escape'], False),
        ('duplicate', ['Player.exe'], False),
        ('backup', ['BackUpThisFolder_ButDontShipItWithYourGame/file'], False),
    ]
    with tempfile.TemporaryDirectory() as folder:
        path = pathlib.Path(folder) / 'test.zip'
        for label, extra, valid in cases:
            with zipfile.ZipFile(path, 'w') as archive:
                for name in ['Player.exe', 'UnityPlayer.dll', 'Player_Data/globalgamemanagers'] + extra:
                    archive.writestr(name, b'test')
            digest = hashlib.sha256(path.read_bytes()).hexdigest()
            with patch.dict(globals(), SOURCE_DIGEST=digest):
                try:
                    verify_distribution(path)
                    accepted = True
                except ValueError:
                    accepted = False
            if accepted != valid:
                raise AssertionError(label)
        try:
            verify_distribution(path)
        except ValueError:
            pass
        else:
            raise AssertionError('Wrong hash accepted')
    print('Six distribution guard tests passed; no Unity calls')


def main():
    if sys.argv[1:] == ['--publish-verified']:
        publish_verified()
        return
    if sys.argv[1:] == ['--self-test']:
        test_distribution_guards()
        return
    if sys.argv[1:] in (['--reuse-release'], ['--publish-reused']):
        reuse_release(sys.argv[1:] == ['--publish-reused'])
        return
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
    folder = pathlib.Path(os.environ['RUNNER_TEMP']) / 'current-build'
    folder.mkdir(exist_ok=True)
    output = folder / 'omalley-windows-x64.zip'
    # Keep Unity's original ZIP separate and omit its development backup from distribution.
    import io
    with zipfile.ZipFile(io.BytesIO(content)) as source:
        names = source.namelist()
        if len(names) != len(set(names)) or any(
                chr(92) in n or pathlib.PurePosixPath(n).is_absolute() or
                '..' in pathlib.PurePosixPath(n).parts or ':' in n for n in names):
            sys.exit('Unsafe or duplicate source ZIP entries')
        if source.testzip() is not None:
            sys.exit('Source ZIP integrity check failed')
        with zipfile.ZipFile(output, 'w', compression=zipfile.ZIP_DEFLATED) as target:
            for entry in source.infolist():
                if 'BackUpThisFolder_ButDontShipItWithYourGame' not in entry.filename:
                    with source.open(entry) as src, target.open(entry, 'w') as dst:
                        import shutil
                        shutil.copyfileobj(src, dst)
    with output.open('rb') as stream:
        digest = hashlib.file_digest(stream, 'sha256').hexdigest()
    verify_distribution(output, digest)
    checksum = output.with_suffix('.zip.sha256')
    checksum.write_text(f'{digest}  {output.name}\n', encoding='ascii')
    manifest = {
        'source_commit': sha, 'unity_build': number, 'unity_version': '6000.6.2f1',
        'workflow_run_id': os.environ.get('GITHUB_RUN_ID'),
        'run_url': f"https://github.com/{os.environ.get('GITHUB_REPOSITORY')}/actions/runs/{os.environ.get('GITHUB_RUN_ID')}",
        'sha256': digest, 'source_zip_sha256': hashlib.sha256(content).hexdigest(),
        'tests': {'editmode_passed': tests['passed'], 'editmode_failed': tests['failed'],
                  'playmode_passed': play.get('passed', 0), 'playmode_failed': play.get('failed')},
    }
    (folder / 'provenance.json').write_text(json.dumps(manifest, indent=2) + '\n', encoding='utf-8')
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
