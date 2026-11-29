#!/usr/bin/env python3
"""Read-only verification of service-account access to the existing target and build."""
from unity_api import PATH, request


def main():
    target = request(PATH)
    print('Target: readable')
    build = request(PATH + '/builds/3')
    print('Build #3: readable')
    print('Build status:', build.get('buildStatus', 'not reported'))
    print('Built revision:', build.get('lastBuiltRevision', 'not reported'))
    tests = build.get('testResults') or {}
    for key, label in [('unit_test_editmode', 'EditMode'), ('unit_test_playmode', 'PlayMode')]:
        item = tests.get(key) or {}
        print(f"{label}: passed={item.get('passed', 'not reported')}, failed={item.get('failed', 'not reported')}")
    links = build.get('links') or {}
    artifacts = links.get('artifacts') or []
    primary = links.get('download_primary') or {}
    print('Artifact metadata entries:', len(artifacts) if isinstance(artifacts, list) else 'unexpected format')
    print('Primary download link present:', bool(primary.get('href')) if isinstance(primary, dict) else False)
    if not isinstance(target, dict) or not isinstance(build, dict):
        raise SystemExit('Unexpected API response')


if __name__ == '__main__':
    main()
