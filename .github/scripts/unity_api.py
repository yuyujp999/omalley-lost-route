#!/usr/bin/env python3
import hashlib
import json
import os
import pathlib
import sys
import zipfile
from unity_api import PATH, request, download_artifact

state = pathlib.Path(os.environ['RUNNER_TEMP']) / 'unity-build-result.json'
info = json.loads(state.read_text(encoding='utf-8'))

build = request(PATH + f"/builds/{info['build']}")

if str(build.get('lastBuiltRevision', '')).lower() != info['sha']:
    sys.exit('Artifact commit mismatch')

links = build.get('links') or {}
primary = links.get('download_primary') or {}
href = primary.get('href')

if not isinstance(href, str) or not href:
    sys.exit('Primary artifact download endpoint missing')

content = download_artifact(href)

output = pathlib.Path(os.environ['RUNNER_TEMP']) / 'omalley-diagnostic.zip'
output.write_bytes(content)

with zipfile.ZipFile(output) as archive:
    names = set(archive.namelist())

    if not any(n.lower().endswith('.exe') and '/' not in n for n in names):
        sys.exit('Windows executable missing')

    if 'UnityPlayer.dll' not in names or not any('_Data/globalgamemanagers' in n for n in names):
        sys.exit('Required Unity files missing')

    if archive.testzip() is not None:
        sys.exit('ZIP integrity check failed')

print('Artifact SHA-256: ' + hashlib.sha256(content).hexdigest())
print('Artifact verified in runner temporary storage; publication disabled.')