#!/usr/bin/env python3
"""Read-only verification of service-account access, without historic build IDs."""
from unity_api import PATH, request


def main():
    target = request(PATH)
    if not isinstance(target, dict):
        raise SystemExit('Unexpected target response')
    print('Target: readable')
    builds = request(PATH + '/builds?per_page=1&page=1')
    if not isinstance(builds, list):
        raise SystemExit('Unexpected build list response')
    print('Recent build list: readable; count on page:', len(builds))
    if builds:
        number = builds[0].get('build')
        if type(number) is not int:
            raise SystemExit('Unexpected build number')
        build = request(PATH + f'/builds/{number}')
        print('Most recent build readable:', number)
        print('Build status:', build.get('buildStatus', 'not reported'))
        for key, label in [('unit_test_editmode', 'EditMode'), ('unit_test_playmode', 'PlayMode')]:
            item = (build.get('testResults') or {}).get(key) or {}
            print(f"{label}: passed={item.get('passed', 'not reported')}, failed={item.get('failed', 'not reported')}")
        print('Primary artifact metadata present:', bool(((build.get('links') or {}).get('download_primary') or {}).get('href')))


if __name__ == '__main__':
    main()
