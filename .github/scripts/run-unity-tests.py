#!/usr/bin/env python3
import json
import os
import re
import sys
import time
from unity_api import PATH, request

sha = os.environ['GITHUB_SHA'].lower()
if os.environ.get('GITHUB_REF') != 'refs/heads/develop' or not re.fullmatch(r'[a-f0-9]{40}', sha):
    sys.exit('Invalid branch or commit')
recent = request(PATH + '/builds?per_page=50&page=1')
if not isinstance(recent, list):
    sys.exit('Unexpected build list response')
active = {'queued', 'senttobuilder', 'assignedtobuilder', 'started', 'running', 'inprogress', 'building'}
for item in recent:
    if str(item.get('buildStatus', '')).lower() in active:
        sys.exit('A build is already active; no new build requested')
    revision = str(item.get('lastBuiltRevision') or item.get('requestedRevision') or '').lower()
    if revision == sha and str(item.get('buildStatus', '')).lower() in {'success', 'succeeded'}:
        sys.exit('This commit already has a successful build; refusing duplicate')
# Never automatically retry POST: a timeout could mean the build was accepted.
created = request(PATH + '/builds', {'branch':'develop', 'commit':sha, 'clean':False})
if isinstance(created, list) and len(created) == 1:
    created = created[0]
number = created.get('build') if isinstance(created, dict) else None
if not isinstance(number, int):
    sys.exit('Could not establish build number; inspect Unity before retrying')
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
    sys.exit('Timed out; check Unity before retrying. Remote build was not canceled.')
if str(result.get('lastBuiltRevision', '')).lower() != sha:
    sys.exit('Unity built a different or unreported commit')
tests = result.get('testResults') or {}
edit = tests.get('unit_test_editmode') or {}
if not isinstance(edit.get('passed'), int) or edit['passed'] < 1 or edit.get('failed') != 0:
    sys.exit('EditMode test results missing, empty, or failing')
play = tests.get('unit_test_playmode') or {}
if isinstance(play.get('failed'), int) and play['failed'] != 0:
    sys.exit('PlayMode tests failed')
print(f"EditMode: {edit['passed']} passed, {edit['failed']} failed")
if not isinstance(play.get('passed'), int) or play.get('passed') == 0:
    print('PlayMode: no independent tests reported')
else:
    print(f"PlayMode: {play['passed']} passed, {play.get('failed')} failed")
with open(os.path.join(os.environ['RUNNER_TEMP'], 'unity-build-result.json'), 'w', encoding='utf-8') as f:
    json.dump({'build': number, 'sha':sha}, f)
