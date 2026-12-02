#!/usr/bin/env python3
"""Build the exact revision or reuse its successful existing Unity build."""
import json
import os
import pathlib
import re
import sys
import time
from unity_api import PATH, request


def validate(result, sha):
    if str(result.get('buildStatus', '')).lower() not in {'success', 'succeeded'}:
        raise ValueError('Unity build did not succeed')
    if str(result.get('lastBuiltRevision', '')).lower() != sha:
        raise ValueError('Unity built a different or unreported revision')
    tests = result.get('testResults') or {}
    edit = tests.get('unit_test_editmode') or {}
    if type(edit.get('passed')) is not int or edit['passed'] < 1 or edit.get('failed') != 0:
        raise ValueError('EditMode results missing, empty or failing')
    play = tests.get('unit_test_playmode') or {}
    if play.get('failed') not in (None, 0) or (play.get('passed') and play.get('failed') != 0):
        raise ValueError('PlayMode tests failed')
    print(f"EditMode: {edit['passed']} passed, {edit['failed']} failed")
    print('PlayMode:', 'no independent tests reported' if not play.get('passed') else str(play['passed']) + ' passed')


def main():
    sha = os.environ.get('BUILD_COMMIT', '').lower()
    if not re.fullmatch(r'[a-f0-9]{40}', sha):
        sys.exit('Invalid revision')
    ref = os.environ.get('GITHUB_REF', '')
    if ref in {'refs/heads/main', 'refs/heads/develop', 'refs/heads/multimedia'}:
        source_branch = ref.removeprefix('refs/heads/')
    elif ref.startswith('refs/tags/v'):
        source_branch = 'develop'
    else:
        sys.exit('Unsupported build reference')
    for name in ('UNITY_SERVICE_ACCOUNT_KEY_ID', 'UNITY_SERVICE_ACCOUNT_SECRET_KEY'):
        if not os.environ.get(name):
            sys.exit(f'Missing repository secret: {name}')
    found = None
    # Check all pages; refuse to launch if the listing exceeds the safety bound.
    for page in range(1, 21):
        recent = request(PATH + f'/builds?per_page=100&page={page}')
        if not isinstance(recent, list):
            sys.exit('Unexpected build list response')
        for item in recent:
            status = str(item.get('buildStatus', '')).lower()
            if status in {'queued', 'senttobuilder', 'assignedtobuilder', 'started', 'running', 'inprogress', 'building'}:
                sys.exit('A build is active; no duplicate requested')
            revision = str(item.get('lastBuiltRevision') or item.get('requestedRevision') or '').lower()
            if found is None and revision == sha and status in {'success', 'succeeded'} and not item.get('deletedArtifacts'):
                found = item.get('build')
        if len(recent) < 100:
            break
    else:
        sys.exit('Build history exceeds safety limit; no build requested')
    if type(found) is int:
        number = found
        print(f'Reusing build #{number} for the exact revision')
    else:
        # Never automatically retry POST: timeout can mean it succeeded remotely.
        created = request(PATH + '/builds', {'branch':source_branch, 'commit':sha, 'clean':False})
        if isinstance(created, list) and len(created) == 1:
            created = created[0]
        number = created.get('build') if isinstance(created, dict) else None
        if type(number) is not int:
            sys.exit('Unknown build outcome; inspect Unity before retrying')
        print(f'Unity build #{number} requested', flush=True)
    deadline = time.monotonic() + 7200
    while time.monotonic() < deadline:
        result = request(PATH + f'/builds/{number}')
        status = str(result.get('buildStatus', '')).lower()
        print(f'Build #{number}: {status}', flush=True)
        if status in {'success', 'succeeded'}:
            break
        if status in {'failure', 'failed', 'canceled', 'cancelled'}:
            sys.exit('Unity build did not succeed')
        time.sleep(30)
    else:
        sys.exit('Timed out; inspect Unity before retrying. Build not canceled.')
    validate(result, sha)
    state = pathlib.Path(os.environ['RUNNER_TEMP']) / 'unity-build-result.json'
    state.write_text(json.dumps({'build': number, 'sha': sha}), encoding='utf-8')
    if os.environ.get('GITHUB_OUTPUT'):
        with open(os.environ['GITHUB_OUTPUT'], 'a', encoding='utf-8') as out:
            out.write(f'build_number={number}\n')


if __name__ == '__main__':
    main()
