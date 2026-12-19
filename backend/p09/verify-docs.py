#!/usr/bin/env python3
"""Check P09 documentation links, documented configuration names and pinned inputs."""
import argparse
import html
import json
import os
from pathlib import Path
import re
import subprocess
import urllib.parse
import xml.etree.ElementTree as ET

ROOT = Path(__file__).resolve().parents[2]


def git(*arguments):
    return subprocess.check_output(['git', '-c', 'safe.directory=' + ROOT.as_posix(), *arguments], cwd=ROOT, text=True).strip()


def anchors(file):
    text = file.read_text(encoding='utf-8-sig')
    values = set(re.findall(r'<a\s+id=["\']([^"\']+)', text))
    counts = {}
    for heading in re.findall(r'^#{1,6}\s+(.+?)\s*#*$', text, re.M):
        heading = re.sub(r'\[([^]]+)\]\([^)]+\)', r'\1', heading)
        heading = re.sub(r'<[^>]*>|[`*~]', '', heading)
        slug = re.sub(r'[^\w -]', '', html.unescape(heading).lower()).replace(' ', '-')
        number = counts.get(slug, 0)
        counts[slug] = number + 1
        values.add(slug if number == 0 else slug + '-' + str(number))
    return values


def main():
    os.umask(0o077)
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output')
    args = parser.parse_args()
    output = Path(args.output).resolve() if args.output else None
    if output is not None and output.exists():
        raise RuntimeError('Preserve earlier documentation check evidence.')
    files = [ROOT / 'README.md', ROOT / 'backend/README.md', ROOT / 'backend/P09_OPERATIONS.md', ROOT / 'backend/p09/README.md']
    files += sorted((ROOT / 'planning/phase-09').rglob('*.md'))
    links = 0
    fragments = 0
    for file in files:
        text = file.read_text(encoding='utf-8-sig')
        for raw in re.findall(r'\[[^\]]*\]\(([^)]+)\)', text):
            target = urllib.parse.urlsplit(raw.strip('<>'))
            if target.scheme or target.netloc:
                continue
            local = (file.parent / urllib.parse.unquote(target.path)).resolve() if target.path else file
            if not local.exists():
                raise RuntimeError('Broken local documentation link: ' + str(file.relative_to(ROOT)) + ' -> ' + raw)
            if target.fragment:
                if not local.is_file() or urllib.parse.unquote(target.fragment) not in anchors(local):
                    raise RuntimeError('Broken documentation anchor: ' + str(file.relative_to(ROOT)) + ' -> ' + raw)
                fragments += 1
            links += 1
    configuration = {'ConnectionStrings__Application'}
    for file in (ROOT / 'backend/src').rglob('*.cs'):
        text = file.read_text(encoding='utf-8-sig')
        configuration.update(value.replace(':', '__') for value in re.findall(r'configuration\["([A-Za-z0-9:]+)"\]', text))
        configuration.update(value.replace(':', '__') for value in re.findall(r'configuration\.GetValue(?:<[^>]+>)?\("([A-Za-z0-9:]+)"', text))
    guide = (ROOT / 'backend/P09_OPERATIONS.md').read_text(encoding='utf-8-sig')
    missing = sorted(value for value in configuration if value not in guide)
    if missing:
        raise RuntimeError('Configuration names absent from P09 guide: ' + ', '.join(missing))
    sdk = json.loads((ROOT / 'global.json').read_text(encoding='utf-8-sig'))['sdk']['version']
    dockerfile = (ROOT / 'backend/Dockerfile').read_text(encoding='utf-8-sig')
    if sdk != '10.0.405' or 'sdk:' + sdk + '@sha256:' not in dockerfile or 'aspnet:10.0.16@sha256:' not in dockerfile:
        raise RuntimeError('Pinned SDK/runtime documentation inputs differ.')
    if sdk not in guide or '10.0.16' not in guide or '1.99.0' not in guide:
        raise RuntimeError('Guide is missing the actual SDK/runtime/CLI versions.')
    projects = ET.fromstring((ROOT / 'backend/HawalekNow.slnx').read_text(encoding='utf-8-sig')).findall('.//Project')
    if len(projects) != 7 or any(not (ROOT / 'backend' / value.attrib['Path']).with_name('packages.lock.json').is_file() for value in projects):
        raise RuntimeError('Expected all seven locked projects.')
    template = json.loads((ROOT / 'backend/postman/HawalekNow.P09.Local.postman_environment.json').read_text(encoding='utf-8-sig'))
    if not template['values'] or any(value['value'] != '' for value in template['values']):
        raise RuntimeError('Tracked Postman environment must contain only blank values.')
    package = json.loads((ROOT / 'backend/p09/package.json').read_text(encoding='utf-8-sig'))
    collection = json.loads((ROOT / 'backend/postman/HawalekNow.P09.postman_collection.json').read_text(encoding='utf-8-sig'))
    if package['dependencies']['postman-cli'] != '1.99.0' or len(collection['item']) != 88:
        raise RuntimeError('Documented CLI or collection shape differs.')
    dirty = bool(git('status', '--porcelain', '--untracked-files=normal', '--', '.', ':!docs/TARGET_SCHEDULE.md'))
    proof = {'kind': 'Static documentation source/link/config consistency', 'status': 'Passed', 'sourceHead': git('rev-parse', 'HEAD'),
             'sourceHasUncommittedChanges': dirty, 'markdownFiles': len(files), 'localLinksChecked': links,
             'localAnchorsChecked': fragments, 'documentedConfigurationKeys': sorted(configuration),
             'lockedProjects': len(projects), 'sdk': sdk, 'runtime': '10.0.16', 'postmanCli': '1.99.0',
             'collectionItems': len(collection['item']), 'trackedEnvironmentValuesBlank': True,
             'runtimeExecutionClaimed': False, 'personalTrial': 'Deferred', 'teaching': 'Deferred'}
    if output is not None:
        output.parent.mkdir(parents=True, exist_ok=True)
        with output.open('x', encoding='utf-8') as stream:
            stream.write(json.dumps(proof, indent=2) + '\n')
    print('P09_DOCUMENTATION_STATIC_PROOF=' + json.dumps(proof, separators=(',', ':')))
    print(f'P09 documentation static check: {len(files)} files, {links} local links, {len(configuration)} configuration names; runtime execution separate.')


if __name__ == '__main__':
    main()
