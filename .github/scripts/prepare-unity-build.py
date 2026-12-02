#!/usr/bin/env python3
"""Validate the checked-out Unity project before requesting a cloud build."""
import os
import pathlib
import re
import subprocess
import sys

root = pathlib.Path(__file__).resolve().parents[2]
project = root / 'OmalleyLostRoute'
sha = os.environ.get('BUILD_COMMIT', '')
ref = os.environ.get('GITHUB_REF', '')
if ref not in {'refs/heads/main', 'refs/heads/develop', 'refs/heads/multimedia'} and not ref.startswith('refs/tags/v'):
    sys.exit('Only main, develop, multimedia and version tags are permitted.')
if not re.fullmatch(r'[0-9a-f]{40}', sha):
    sys.exit('Invalid commit SHA.')
head = subprocess.check_output(['git', 'rev-parse', 'HEAD'], cwd=root, text=True).strip()
if head != sha:
    sys.exit('Checked-out commit does not match requested build commit.')
version = (project / 'ProjectSettings' / 'ProjectVersion.txt').read_text(encoding='utf-8')
if not re.search(r'^m_EditorVersion:\s*6000\.6\.2f1\s*$', version, re.M):
    sys.exit('Unexpected Unity version.')
for path in (project / 'Assets').rglob('*.mp4'):
    with path.open('rb') as asset:
        if asset.read(64).startswith(b'version https://git-lfs.github.com/spec/'):
            sys.exit(f'Unresolved Git LFS pointer: {path.relative_to(root)}')
print('Environment checks passed for Unity 6000.6.2f1.')
