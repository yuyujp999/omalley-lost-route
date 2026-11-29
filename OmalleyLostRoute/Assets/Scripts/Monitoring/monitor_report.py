#!/usr/bin/env python3
"""Summarize monitoring session files without classifying unclean exits as crashes."""
import argparse
import json
from pathlib import Path


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('directory', type=Path, help='Monitoring/Player or Monitoring/Editor')
    parser.add_argument('--version', help='Filter by exact game version')
    args = parser.parse_args()
    if not args.directory.is_dir():
        parser.error('Directory does not exist')
    sessions, unreadable = [], 0
    for path in sorted(args.directory.glob('*.session.json')):
        try:
            obj = json.loads(path.read_text(encoding='utf-8-sig'))
            if args.version and obj.get('game_version') != args.version:
                continue
            sessions.append(obj)
        except (OSError, ValueError):
            unreadable += 1
    clean = sum(s.get('status') == 'closed_cleanly' for s in sessions)
    print(json.dumps({
        'directory': str(args.directory), 'version_filter': args.version,
        'session_files_readable': len(sessions), 'closed_cleanly': clean,
        'not_observed_closing': len(sessions) - clean, 'unreadable_session_files': unreadable,
        'confirmed_crash_count': None, 'crash_free_percent': None,
        'note': 'Unclosed sessions may be running or interrupted; they are not confirmed crashes.',
        'sessions': sessions,
    }, ensure_ascii=False, indent=2))


if __name__ == '__main__':
    main()
