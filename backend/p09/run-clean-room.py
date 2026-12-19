#!/usr/bin/env python3
"""Clone the exact source into a new owned directory and execute Docker bootstrap from that clone."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import stat
import subprocess
import tempfile
import uuid

ROOT = Path(__file__).resolve().parents[2]
PRIOR_PACKAGING = 'a5b7aa478a611c6c27194be56ec5813e3591e2ca'


def main():
    os.umask(0o077)
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output', required=True)
    args = parser.parse_args()
    if os.name != 'posix':
        raise RuntimeError('Clean-room requires Linux Docker; Windows local Docker is not assumed available.')
    output = Path(args.output).resolve()
    if output.exists():
        raise RuntimeError('Preserve earlier evidence; output must be new.')
    parent = Path(tempfile.mkdtemp(prefix='HN_P09_CleanRoom_')).resolve()
    owner = 'p09-clean-' + uuid.uuid4().hex
    marker = parent / '.owner'
    marker.write_text(owner)
    checkout = parent / 'clone'
    log_file = (parent / 'private-bootstrap.log').open('w')
    head = subprocess.check_output(['git', 'rev-parse', 'HEAD'], cwd=ROOT, text=True).strip()
    images = []
    probes = []
    stage = 'independent clone'
    proof = {'schema': 1, 'kind': 'Actual fresh-clone Docker clean-room', 'sourceHead': head,
             'status': 'Failed', 'personalTrial': 'Deferred', 'teaching': 'Deferred'}

    def command(argv, cwd=checkout, env=None, capture=False):
        print('P09 clean-room stage: ' + stage + '; command=' + Path(argv[0]).name, flush=True)
        result = subprocess.run(argv, cwd=cwd, env=env, text=True, stdout=subprocess.PIPE if capture else log_file, stderr=log_file)
        if result.returncode:
            proof['commandFailure'] = {'program': Path(argv[0]).name, 'exitCode': result.returncode}
            raise RuntimeError('Clean-room command failed at ' + stage)
        return result.stdout.strip() if capture else None

    def public_configuration_probe(name, image):
        if subprocess.run(['docker', 'container', 'inspect', name], stdout=log_file, stderr=log_file).returncode == 0:
            raise RuntimeError('Refusing to reuse a probe container.')
        probes.append(name)
        result = subprocess.run(['docker', 'run', '--rm', '--name', name,
                                 '--label', 'io.hawaleknow.clean-room-owner=' + owner,
                                 '--network', 'none', '--read-only', '--entrypoint', 'sh', image, '-c',
                                 'id -u; stat -c "%n:%u:%a" /app/appsettings.json /app/appsettings.Development.json; test -r /app/appsettings.json && test -r /app/appsettings.Development.json'],
                                text=True, stdout=subprocess.PIPE, stderr=log_file)
        lines = result.stdout.splitlines()
        if len(lines) != 3 or lines[0] != '1654' or any(not re.fullmatch(r'/app/appsettings(?:\.Development)?\.json:0:[0-7]{3}', line) for line in lines[1:]):
            raise RuntimeError('Unexpected public configuration permission observation.')
        return {'uid': 1654, 'readExitCode': result.returncode, 'publicConfigModes': lines[1:]}

    try:
        command(['git', 'clone', '--no-hardlinks', '--no-checkout', str(ROOT), str(checkout)], cwd=ROOT)
        command(['git', 'checkout', '--detach', head])
        cloned_head = command(['git', 'rev-parse', 'HEAD'], capture=True)
        if cloned_head != head or (checkout / '.git/objects/info/alternates').exists():
            raise RuntimeError('Clone is not independent or does not match the tested source.')
        forbidden = []
        for path in checkout.rglob('*'):
            relative = path.relative_to(checkout)
            if '.git' in relative.parts:
                continue
            if path.name.lower() in {'bin', 'obj', 'node_modules', '.env', 'secrets.json'} or path.name.endswith('.Local.json'):
                forbidden.append(str(relative))
        if forbidden:
            raise RuntimeError('Fresh clone contains generated outputs or local configuration.')
        proof['clone'] = {'headSha': cloned_head, 'independentGitObjects': True, 'localInputsBeforeBootstrap': 0,
                          'method': 'git clone --no-hardlinks --no-checkout; detached exact head; no copied worktree outputs'}
        public_modes = {}
        for name in ['appsettings.json', 'appsettings.Development.json']:
            path = checkout / 'backend/src/HawalekNow.Api' / name
            os.chmod(path, 0o600)
            public_modes[name] = oct(stat.S_IMODE(path.stat().st_mode))
        proof['clone']['restrictivePublicConfigInputModes'] = public_modes
        stage = 'documented fresh SDK bootstrap'
        if command(['dotnet', '--version'], capture=True) != '10.0.405':
            raise RuntimeError('Wrong SDK selected.')
        runtimes = command(['dotnet', '--list-runtimes'], capture=True)
        if not all(re.search(r'^' + name + r' 10\.0\.16 ', runtimes, re.M) for name in ['Microsoft.NETCore.App', 'Microsoft.AspNetCore.App']):
            raise RuntimeError('Patched runtimes missing.')
        command(['dotnet', 'restore', 'backend/HawalekNow.slnx', '--locked-mode', '--force', '--no-http-cache', '-p:HawalekNowAuditGate=true'])
        audit_file = parent / 'nuget-audit.json'
        report = command(['dotnet', 'package', 'list', '--project', 'backend/HawalekNow.slnx', '--vulnerable', '--include-transitive',
                          '--no-restore', '--format', 'json', '--output-version', '1'], capture=True)
        audit_file.write_text(report)
        command(['pwsh', './backend/verify-nuget-audit.ps1', '-ReportPath', str(audit_file)])
        audited = json.loads(report)
        findings = sum(len(package.get('vulnerabilities', []))
                       for project in audited['projects']
                       for framework in project.get('frameworks', [])
                       for package in framework.get('topLevelPackages', []) + framework.get('transitivePackages', []))
        if findings:
            raise RuntimeError('Clean-room evidence requires zero direct and transitive findings, including Low.')
        command(['dotnet', 'build', 'backend/HawalekNow.slnx', '--configuration', 'Release', '--no-restore', '--disable-build-servers', '-m:1'])
        command(['npm', 'ci', '--prefix', 'backend/p09', '--ignore-scripts', '--no-fund'])
        command(['npm', 'audit', '--prefix', 'backend/p09', '--audit-level=low'])
        command(['node', 'backend/p09/build-collection.cjs', '--check'])
        proof['freshBootstrap'] = {'sdk': '10.0.405', 'runtime': '10.0.16', 'forcedLockedRestore': True,
                                   'auditedProjects': len(audited['projects']), 'directAndTransitiveFindings': findings,
                                   'releaseBuild': True, 'npmInstallHooks': False, 'copiedBinObjOrNodeModules': False}
        stage = 'fresh pinned Docker image builds'
        sql_image = 'hawaleknow/p09-sql:' + owner
        api_image = 'hawaleknow/p09-api:' + owner
        for name, context, dockerfile in [(sql_image, 'docker/sql', None), (api_image, '.', 'backend/Dockerfile')]:
            existing = subprocess.run(['docker', 'image', 'inspect', name], stdout=log_file, stderr=log_file)
            if existing.returncode == 0:
                raise RuntimeError('Refusing to overwrite an existing image tag.')
            images.append(name)
            argv = ['docker', 'build', '--no-cache', '--platform', 'linux/amd64', '--tag', name,
                    '--label', 'io.hawaleknow.clean-room-owner=' + owner, '--label', 'io.hawaleknow.source-head=' + head]
            if dockerfile:
                argv += ['--file', dockerfile]
            command(argv + [context])
        image_proof = []
        for name in images:
            metadata = json.loads(command(['docker', 'image', 'inspect', name], capture=True))[0]
            if metadata['Config']['Labels'].get('io.hawaleknow.clean-room-owner') != owner:
                raise RuntimeError('Image ownership mismatch.')
            image_proof.append({'role': 'SQL/FTS' if name == sql_image else 'API', 'id': metadata['Id'],
                                'sourceHead': metadata['Config']['Labels'].get('io.hawaleknow.source-head'), 'noCache': True})
        proof['images'] = image_proof
        stage = 'actual restrictive-mode packaging regression'
        prior_file = parent / 'prior-packaging.Dockerfile'
        prior_bytes = subprocess.check_output(['git', 'show', PRIOR_PACKAGING + ':backend/Dockerfile'], cwd=checkout)
        prior_file.write_bytes(prior_bytes)
        prior_image = 'hawaleknow/p09-before-permissions:' + owner
        if subprocess.run(['docker', 'image', 'inspect', prior_image], stdout=log_file, stderr=log_file).returncode == 0:
            raise RuntimeError('Refusing to replace a prior-packaging image tag.')
        images.append(prior_image)
        command(['docker', 'build', '--no-cache', '--platform', 'linux/amd64', '--tag', prior_image,
                 '--label', 'io.hawaleknow.clean-room-owner=' + owner, '--label', 'io.hawaleknow.source-head=' + head,
                 '--label', 'io.hawaleknow.packaging-source=' + PRIOR_PACKAGING, '--file', str(prior_file), '.'])
        prior_metadata = json.loads(command(['docker', 'image', 'inspect', prior_image], capture=True))[0]
        if prior_metadata['Config']['Labels'].get('io.hawaleknow.clean-room-owner') != owner or prior_metadata['Config']['Labels'].get('io.hawaleknow.packaging-source') != PRIOR_PACKAGING:
            raise RuntimeError('Prior-packaging comparison image ownership/provenance mismatch.')
        before = public_configuration_probe(owner + '-permissions-before', prior_image)
        after = public_configuration_probe(owner + '-permissions-after', api_image)
        proof['packagingRegression'] = {'kind': 'Actual non-root restrictive-mode comparison',
                                        'priorPackagingSource': PRIOR_PACKAGING,
                                        'priorDockerfileSha256': hashlib.sha256(prior_bytes).hexdigest(),
                                        'priorImageId': prior_metadata['Id'],
                                        'sameFreshApplicationSource': head, 'before': before, 'after': after}
        if before['readExitCode'] != 1 or after['readExitCode'] != 0 or any(not mode.endswith(':600') for mode in before['publicConfigModes']) or any(not mode.endswith(':644') for mode in after['publicConfigModes']):
            raise RuntimeError('Packaging regression must reproduce the old failure and prove corrected non-root reads.')
        stage = 'Docker bootstrap and actual journeys from clone'
        child_output = parent / 'bootstrap-result.json'
        command(['python3', str(checkout / 'backend/p09/clean-room-bootstrap.py'), '--api-image', api_image, '--sql-image', sql_image,
                 '--owner', owner, '--root', str(parent / 'runtime'), '--output', str(child_output)])
        proof['bootstrap'] = json.loads(child_output.read_text())
        if proof['bootstrap']['status'] != 'Passed':
            raise RuntimeError('Cloned Docker bootstrap failed.')
        if command(['git', 'rev-parse', 'HEAD'], capture=True) != head:
            raise RuntimeError('Clone source moved during bootstrap.')
        proof['status'] = 'Passed'
    except Exception as error:
        proof.update({'failedStage': stage, 'errorType': type(error).__name__})
        child = parent / 'bootstrap-result.json'
        if child.is_file():
            proof['bootstrap'] = json.loads(child.read_text())
    finally:
        cleanup = True
        for name in reversed(probes):
            result = subprocess.run(['docker', 'container', 'inspect', name], text=True, stdout=subprocess.PIPE, stderr=log_file)
            if result.returncode == 0:
                metadata = json.loads(result.stdout)[0]
                if metadata['Config']['Labels'].get('io.hawaleknow.clean-room-owner') != owner:
                    cleanup = False
                    continue
                cleanup &= subprocess.run(['docker', 'container', 'rm', '--force', name], stdout=log_file, stderr=log_file).returncode == 0
        proof['ownedPermissionProbesRemoved'] = cleanup
        for name in reversed(images):
            result = subprocess.run(['docker', 'image', 'inspect', name], text=True, stdout=subprocess.PIPE, stderr=log_file)
            if result.returncode == 0:
                metadata = json.loads(result.stdout)[0]
                if metadata['Config']['Labels'].get('io.hawaleknow.clean-room-owner') != owner:
                    cleanup = False
                    continue
                cleanup &= subprocess.run(['docker', 'image', 'rm', name], stdout=log_file, stderr=log_file).returncode == 0
        proof['ownedImagesRemoved'] = cleanup
        log_file.close()
        if parent.parent != Path(tempfile.gettempdir()).resolve() or not re.fullmatch(r'HN_P09_CleanRoom_[A-Za-z0-9_]+', parent.name) or parent.is_symlink() or marker.read_text() != owner:
            raise RuntimeError('Refusing cleanup outside exact owned clone directory.')
        shutil.rmtree(parent)
        proof['ownedCloneRemoved'] = True
        output.parent.mkdir(parents=True, exist_ok=True)
        output.write_text(json.dumps(proof, indent=2) + '\n')
        print('P09_CLEAN_ROOM_PROOF=' + json.dumps(proof, separators=(',', ':')))
        print('P09 clean-room: ' + proof['status'] + '; stage=' + stage + '; owned image cleanup=' + str(cleanup))
    return 0 if proof['status'] == 'Passed' and cleanup else 1


if __name__ == '__main__':
    raise SystemExit(main())
