#!/usr/bin/env python3
"""Bootstrap only newly owned Docker resources from the exact independent clone."""
import argparse
import base64
import hashlib
import ipaddress
import json
import os
from pathlib import Path
import re
import shutil
import secrets
import ssl
import struct
import subprocess
import time
import urllib.error
import urllib.request
import uuid
import zlib
from loopback_relays import start_relays

ROOT = Path(__file__).resolve().parents[2]
MAIL_IMAGE = 'axllent/mailpit:v1.31.6@sha256:23fe39e81bde596a918000b3135c0f85dc8bb4c9ea6be274b051143f3e300387'
LABEL = 'io.hawaleknow.clean-room-owner'


def main():
    os.umask(0o077)
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ['api-image', 'sql-image', 'owner', 'root', 'output']:
        parser.add_argument('--' + name, required=True)
    args = parser.parse_args()
    root = Path(args.root).resolve()
    if not re.fullmatch(r'p09-clean-[a-f0-9]{32}', args.owner) or root.name != 'runtime' or root.exists() or root.parent.is_symlink() or (root.parent / '.owner').read_text() != args.owner:
        raise RuntimeError('Require a new runtime directory under the exact owned clone parent.')
    root.mkdir(mode=0o700)
    output = Path(args.output).resolve()
    if output.exists():
        raise RuntimeError('Preserve earlier bootstrap attempts.')
    log = (root / 'private-runtime.log').open('w')
    resources = {'container': [], 'volume': [], 'network': []}
    close_relays = None
    stage = 'owned resource setup'
    head = subprocess.check_output(['git', 'rev-parse', 'HEAD'], cwd=ROOT, text=True).strip()
    proof = {'schema': 1, 'kind': 'Actual Docker HTTPS journey and persistence', 'sourceHead': head, 'status': 'Failed',
             'personalTrial': 'Deferred', 'teaching': 'Deferred'}
    owner = args.owner

    def command(argv, env=None, capture=False, input_bytes=None):
        result = subprocess.run(argv, cwd=ROOT, env=env, input=input_bytes, text=input_bytes is None,
                                stdout=subprocess.PIPE if capture else log, stderr=log)
        if result.returncode:
            proof['commandFailure'] = {'program': Path(argv[0]).name, 'exitCode': result.returncode}
            raise RuntimeError('Docker bootstrap failed at ' + stage)
        return result.stdout.strip() if capture else None

    def inspect(kind, name):
        result = subprocess.run(['docker', kind, 'inspect', name], text=True, stdout=subprocess.PIPE, stderr=log)
        return json.loads(result.stdout)[0] if result.returncode == 0 else None

    def labels(kind, metadata):
        return metadata.get('Config', {}).get('Labels', {}) if kind in ['container', 'image'] else metadata.get('Labels', {})

    def require_owned(kind, name):
        metadata = inspect(kind, name)
        if metadata is None or labels(kind, metadata).get(LABEL) != owner:
            raise RuntimeError('Resource ownership validation failed.')
        return metadata

    def new_resource(kind, name):
        if inspect(kind, name) is not None:
            raise RuntimeError('Refusing to reuse an existing Docker resource.')
        if name not in resources[kind]:
            resources[kind].append(name)

    def run_container(name, image, options, tail=None):
        new_resource('container', name)
        return command(['docker', 'run', '--name', name, '--label', LABEL + '=' + owner, *options, image, *(tail or [])], capture=True)

    def owned_ip(name, network):
        subnet = require_owned('network', network)['IPAM']['Config'][0]['Subnet']
        address = require_owned('container', name)['NetworkSettings']['Networks'][network]['IPAddress']
        if ipaddress.ip_address(address) not in ipaddress.ip_network(subnet):
            raise RuntimeError('Container relay target is outside the exact owned network.')
        return address

    def wait(check, budget, label):
        deadline = time.monotonic() + budget
        while time.monotonic() < deadline:
            try:
                if check():
                    return
            except (OSError, ValueError):
                pass
            time.sleep(1)
        raise RuntimeError('Readiness budget exceeded: ' + label)

    def env_file(path, values):
        if any('\n' in str(value) or '\r' in str(value) for value in values.values()):
            raise RuntimeError('Invalid generated environment value.')
        path.write_text(''.join(key + '=' + str(value) + '\n' for key, value in values.items()))
        os.chmod(path, 0o600)

    try:
        for image in [args.api_image, args.sql_image]:
            require_owned('image', image)
        proof['dockerVersion'] = command(['docker', 'version', '--format', '{{.Server.Version}}'], capture=True)
        network = owner + '-net'
        new_resource('network', network)
        command(['docker', 'network', 'create', '--internal', '--label', LABEL + '=' + owner, network])
        sql_volume = owner + '-sql-data'
        api_volume = owner + '-api-data'
        for volume in [sql_volume, api_volume]:
            new_resource('volume', volume)
            command(['docker', 'volume', 'create', '--label', LABEL + '=' + owner, volume])
            require_owned('volume', volume)
        if not require_owned('network', network)['Internal']:
            raise RuntimeError('The new test network must be internal.')
        proof['resources'] = {'newOwnedNetwork': True, 'internalNetwork': True, 'newOwnedVolumes': 2,
                              'existingApplicationResourcesUsed': False, 'generatedTestSecrets': True}
        password = 'Clean!9a' + secrets.token_hex(24)
        sql_config = root / 'sql.env'
        env_file(sql_config, {'ACCEPT_EULA': 'Y', 'MSSQL_PID': 'EnterpriseDeveloper', 'MSSQL_MEMORY_LIMIT_MB': '2048', 'MSSQL_SA_PASSWORD': password})
        sql = owner + '-sql'
        mail = owner + '-mail'
        api = owner + '-api'
        run_container(sql, args.sql_image, ['--detach', '--network', network, '--network-alias', 'sql',
                                          '--env-file', str(sql_config), '--mount', 'type=volume,src=' + sql_volume + ',dst=/var/opt/mssql'])
        run_container(mail, MAIL_IMAGE, ['--detach', '--network', network, '--network-alias', 'mail',
                                        '--env', 'MP_DISABLE_VERSION_CHECK=true', '--env', 'MP_BLOCK_REMOTE_CSS_AND_FONTS=true',
                                        '--env', 'MP_SMTP_DISABLE_RDNS=true'])
        sql_env = {**os.environ, 'SQLCMDPASSWORD': password}

        def sql_ready():
            return subprocess.run(['docker', 'exec', '--env', 'SQLCMDPASSWORD', sql, '/opt/mssql-tools18/bin/sqlcmd',
                                   '-S', 'localhost', '-U', 'sa', '-C', '-b', '-l', '2', '-Q', 'SELECT 1'],
                                  env=sql_env, stdout=log, stderr=log).returncode == 0

        wait(sql_ready, 120, 'new SQL')
        stage = 'owned loopback TCP relays into internal network'
        if any(require_owned('container', name)['HostConfig'].get('PortBindings') for name in [sql, mail]):
            raise RuntimeError('Internal services must not publish Docker host ports.')
        relay_ports, close_relays = start_relays({'sql': (owned_ip(sql, network), 1433),
                                                'mail': (owned_ip(mail, network), 8025),
                                                'https': (owned_ip(mail, network), 8443)})
        proof['resources'].update({'hostAccessLoopbackOnly': True, 'dockerPublishedHostPorts': 0, 'ownedTcpRelays': 3})
        mail_url = 'http://127.0.0.1:' + relay_ports['mail']
        wait(lambda: urllib.request.urlopen(mail_url + '/readyz', timeout=2).status == 200, 30, 'new Mailpit')
        stage = 'fresh-clone migrations'
        database = 'HN_P09_Clean_' + uuid.uuid4().hex
        host_env = os.environ.copy()
        host_env['ConnectionStrings__Application'] = f'Server=127.0.0.1,{relay_ports["sql"]};Database={database};User ID=sa;Password={password};Encrypt=True;TrustServerCertificate=True'
        command(['dotnet', 'tool', 'restore'], env=host_env)
        command(['dotnet', 'tool', 'run', 'dotnet-ef', 'database', 'update', '--project', 'backend/src/HawalekNow.Infrastructure',
                 '--configuration', 'Release', '--no-build'], env=host_env)
        count = command(['docker', 'exec', '--env', 'SQLCMDPASSWORD', sql, '/opt/mssql-tools18/bin/sqlcmd',
                         '-S', 'localhost', '-U', 'sa', '-C', '-b', '-h', '-1', '-W', '-d', database,
                         '-Q', 'SET NOCOUNT ON; SELECT COUNT(*) FROM operations.__EFMigrationsHistory'], env=sql_env, capture=True)
        if count != '33':
            raise RuntimeError('Complete migration history not applied.')
        proof['migrationCount'] = 33
        config = {'ConnectionStrings__Application': f'Server=sql,1433;Database={database};User ID=sa;Password={password};Encrypt=True;TrustServerCertificate=True',
                  'P09_CLEAN_ROOM_OWNER': owner,
                  'ASPNETCORE_ENVIRONMENT': 'Development', 'DOTNET_ENVIRONMENT': 'Development', 'Background__Enabled': 'true',
                  'Email__SmtpHost': '127.0.0.1', 'Email__SmtpPort': '1025', 'Jwt__Issuer': owner, 'Jwt__Audience': owner + '-client',
                  'Security__KeyRingPath': '/data/keys', 'FileStorage__Root': '/data/files',
                  'Identity__AdminSeed__Username': 'p09admin', 'Identity__AdminSeed__Email': 'admin@p09.example',
                  'Identity__AdminSeed__Password': 'Clean!9a' + secrets.token_hex(20),
                  'ASPNETCORE_URLS': 'https://+:8443', 'ASPNETCORE_Kestrel__Certificates__Default__Path': '/data/server.pfx',
                  'ASPNETCORE_Kestrel__Certificates__Default__Password': secrets.token_hex(24)}
        for key in ['Identity__IdentifierKey', 'Identity__OtpKey', 'Jwt__SigningKey', 'Outbox__EncryptionKey']:
            config[key] = base64.b64encode(secrets.token_bytes(32)).decode()
        api_config = root / 'api.env'
        env_file(api_config, config)
        for suffix, flag in [('references', '--seed-reference-data'), ('admin', '--seed-admin')]:
            stage = 'explicit ' + suffix + ' CLI seed inside fresh image'
            try:
                run_container(owner + '-seed-' + suffix, args.api_image,
                              ['--rm', '--read-only', '--tmpfs', '/tmp:rw,noexec,nosuid,size=64m', '--network', network, '--env-file', str(api_config)], [flag])
            except RuntimeError:
                # The real command remains Failed. This separate test-only program
                # emits bounded exception types/codes, never messages or settings.
                diagnostic = root / 'diagnostic'
                diagnostic.mkdir()
                empty = diagnostic / 'empty-source'
                empty.mkdir()
                shutil.copyfile(ROOT / 'backend/tests/IntegrationTests/Fixtures/Bootstrap/BootstrapDiagnostics.cs', diagnostic / 'BootstrapDiagnostics.cs')
                (diagnostic / 'Program.cs').write_text('return await HawalekNow.IntegrationTests.Fixtures.Bootstrap.BootstrapDiagnostics.RunAsync(args);\n')
                project = diagnostic / 'BootstrapDiagnostics.csproj'
                project.write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net10.0</TargetFramework><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><RestorePackagesWithLockFile>true</RestorePackagesWithLockFile></PropertyGroup><ItemGroup><FrameworkReference Include="Microsoft.AspNetCore.App" /></ItemGroup></Project>')
                command(['dotnet', 'restore', str(project), '--source', str(empty)])
                command(['dotnet', 'restore', str(project), '--locked-mode', '--force', '--no-http-cache', '--source', str(empty)])
                published = diagnostic / 'publish'
                command(['dotnet', 'publish', str(project), '--configuration', 'Release', '--no-restore', '--output', str(published), '--disable-build-servers', '-m:1'])
                name = owner + '-diagnostic'
                new_resource('container', name)
                result = subprocess.run(['docker', 'run', '--rm', '--name', name, '--label', LABEL + '=' + owner,
                                         '--read-only', '--tmpfs', '/tmp:rw,noexec,nosuid,size=64m', '--network', network,
                                         '--env-file', str(api_config), '--mount', 'type=bind,src=' + str(published / 'BootstrapDiagnostics.dll') + ',dst=/app/BootstrapDiagnostics.dll,readonly',
                                         '--entrypoint', 'dotnet', args.api_image, 'exec', '--depsfile', '/app/HawalekNow.Api.deps.json',
                                         '--runtimeconfig', '/app/HawalekNow.Api.runtimeconfig.json', '/app/BootstrapDiagnostics.dll', suffix],
                                        text=True, stdout=subprocess.PIPE, stderr=log)
                proof['bootstrapDiagnosticExitCode'] = result.returncode
                try:
                    proof['bootstrapDiagnostic'] = json.loads(result.stdout)
                except ValueError:
                    proof['bootstrapDiagnostic'] = {'status': 'Unavailable', 'reason': 'No bounded JSON diagnostic emitted'}
                raise
        stage = 'private TLS and persistent storage initialization'
        cert = root / 'ca.pem'
        key = root / 'server.key'
        pfx = root / 'server.pfx'
        command(['openssl', 'req', '-x509', '-newkey', 'rsa:2048', '-nodes', '-keyout', str(key), '-out', str(cert), '-days', '2',
                 '-subj', '/CN=localhost', '-addext', 'subjectAltName=DNS:localhost,IP:127.0.0.1', '-addext', 'extendedKeyUsage=serverAuth'])
        cert_env = {**os.environ, 'P09_CERT_PASSWORD': config['ASPNETCORE_Kestrel__Certificates__Default__Password']}
        command(['openssl', 'pkcs12', '-export', '-out', str(pfx), '-inkey', str(key), '-in', str(cert), '-passout', 'env:P09_CERT_PASSWORD'], env=cert_env)
        uid = run_container(owner + '-uid', args.api_image, ['--rm', '--read-only', '--entrypoint', 'id'], ['-u'])
        if uid != '1654':
            raise RuntimeError('Unexpected runtime user; no root fallback is permitted.')
        require_owned('volume', api_volume)
        init_name = owner + '-init'
        new_resource('container', init_name)
        command(['docker', 'run', '--rm', '--interactive', '--name', init_name, '--label', LABEL + '=' + owner, '--user', '0',
                 '--entrypoint', 'sh', '--mount', 'type=volume,src=' + api_volume + ',dst=/data', args.api_image, '-c',
                 'umask 077; mkdir -p /data/keys /data/files; cat > /data/server.pfx; chown -R 1654:1654 /data; chmod 700 /data /data/keys /data/files; chmod 600 /data/server.pfx'],
                input_bytes=pfx.read_bytes())
        api_port = relay_ports['https']

        def start_api():
            # Development SMTP deliberately accepts loopback only. Share the owned
            # Mailpit network namespace; the owned host relay carries opaque TLS.
            require_owned('container', mail)
            run_container(api, args.api_image, ['--detach', '--network', 'container:' + mail, '--read-only',
                                               '--tmpfs', '/tmp:rw,noexec,nosuid,size=64m',
                                               '--mount', 'type=volume,src=' + api_volume + ',dst=/data', '--env-file', str(api_config)])
            return 'https://127.0.0.1:' + api_port

        base = start_api()
        tls = ssl.create_default_context(cafile=str(cert))

        def request(path, cookie=None, body=None, csrf=None, method=None):
            headers = {'X-Correlation-ID': 'p09-clean-room'}
            if cookie:
                headers['Cookie'] = cookie
            if csrf:
                headers['X-CSRF-TOKEN'] = csrf
            if body is not None:
                headers['Content-Type'] = 'application/json'
            req = urllib.request.Request(base + path, data=json.dumps(body).encode() if body is not None else None, headers=headers, method=method)
            try:
                with urllib.request.urlopen(req, context=tls, timeout=15) as response:
                    return response.status, response.read()
            except urllib.error.HTTPError as error:
                return error.code, error.read()

        wait(lambda: request('/api/v1/health/live')[0] == 200, 60, 'Docker HTTPS API')
        proof['tlsCertificateValidation'] = True
        proof['developmentSmtp'] = {'loopbackHost': '127.0.0.1', 'sharedOwnedMailpitNetworkNamespace': True}
        proof['developmentDocs'] = {'scalar': request('/scalar/v1')[0], 'openapi': request('/openapi/v1.json')[0]}
        if proof['developmentDocs'] != {'scalar': 200, 'openapi': 200}:
            raise RuntimeError('Development documentation routes failed.')
        stage = 'actual Docker Postman journey'
        def chunk(kind, data):
            return struct.pack('!I', len(data)) + kind + data + struct.pack('!I', zlib.crc32(kind + data))
        png = b'\x89PNG\r\n\x1a\n' + chunk(b'IHDR', struct.pack('!2I5B', 16, 16, 8, 2, 0, 0, 0))
        png += chunk(b'IDAT', zlib.compress((b'\0' + b'\x30\x80\xc0' * 16) * 16)) + chunk(b'IEND', b'')
        (root / 'fixture.png').write_bytes(png)
        values = {'baseUrl': base, 'mailpitUrl': mail_url, 'adminEmail': config['Identity__AdminSeed__Email'],
                  'adminPassword': config['Identity__AdminSeed__Password'], 'testPassword': 'Clean!9a' + secrets.token_hex(20),
                  'runId': uuid.uuid4().hex[:12], 'fixturePath': str(root / 'fixture.png')}
        environment = root / 'environment.json'
        environment.write_text(json.dumps({'values': [{'key': key, 'value': value, 'enabled': True} for key, value in values.items()]}))
        result = root / 'journey-result.json'
        private_state = root / 'private-persistence.json'
        command(['node', 'backend/p09/run-collection.cjs', str(environment), str(cert), str(result), str(private_state)])
        proof['postman'] = json.loads(result.read_text())
        state = json.loads(private_state.read_text())
        if proof['postman']['status'] != 'Passed':
            raise RuntimeError('Docker journey failed.')
        stage = 'runtime non-root read-only and private permission checks'
        metadata = require_owned('container', api)
        actual_uid = command(['docker', 'exec', api, 'id', '-u'], capture=True)
        runtimes = command(['docker', 'exec', api, 'dotnet', '--list-runtimes'], capture=True)
        proof['runtimeObserved'] = {'uid': actual_uid, 'readOnlyRootfs': metadata['HostConfig']['ReadonlyRootfs'],
                                    'frameworkVersions': re.findall(r'^(Microsoft\.[A-Za-z.]+) ([0-9.]+) ', runtimes, re.M)}
        if actual_uid != '1654' or not metadata['HostConfig']['ReadonlyRootfs'] or not all(re.search(r'^' + name + r' 10\.0\.16 ', runtimes, re.M) for name in ['Microsoft.NETCore.App', 'Microsoft.AspNetCore.App']):
            raise RuntimeError('Runtime/user/read-only contract failed.')
        write_probe = subprocess.run(['docker', 'exec', api, 'sh', '-c', 'touch /app/p09-readonly-probe'], stdout=log, stderr=log)
        if write_probe.returncode == 0:
            raise RuntimeError('Read-only root write unexpectedly succeeded.')
        modes = command(['docker', 'exec', api, 'sh', '-c', 'find /data/keys /data/files -type d -printf "%U:directory:%m\n"; find /data/keys /data/files -type f -printf "%U:file:%m\n"'], capture=True).splitlines()
        proof['privatePermissionsObserved'] = {'uniqueModes': sorted(set(modes)), 'entryCount': len(modes)}
        if not modes or not any(':file:' in mode for mode in modes) or any(mode not in ['1654:directory:700', '1654:file:600'] for mode in modes):
            raise RuntimeError('Private storage/key-ring permission contract failed.')
        proof['runtime'] = {'uid': 1654, 'nonRoot': True, 'readOnlyRootfs': True, 'rootWriteRejected': True,
                            'netCore': '10.0.16', 'aspNetCore': '10.0.16', 'privateDirectories700': True,
                            'privateFiles600': True, 'dataFileCount': sum(':file:' in mode for mode in modes)}
        stage = 'SQL restart and API recreation persistence'
        require_owned('container', sql)
        command(['docker', 'restart', sql])
        wait(sql_ready, 120, 'same owned SQL volume after restart')
        require_owned('container', api)
        command(['docker', 'rm', '--force', api])
        base = start_api()
        wait(lambda: request('/api/v1/health/live')[0] == 200, 60, 'recreated API')
        store_status, store_body = request('/api/v1/merchants/store', state['merchantCookie'])
        attachment_status, attachment = request('/api/v1/admin/reports/' + state['reportId'] + '/attachment', state['adminCookie'])
        review_status, _ = request('/api/v1/admin/reports/' + state['reportId'] + '/review', state['adminCookie'],
                                   {'status': 'Resolved', 'rowVersion': state['reportVersion'], 'reason': 'Persistence probe must remain a conflict'}, state['adminCsrf'], 'PUT')
        proof['persistenceObserved'] = {'merchantSessionStatus': store_status, 'adminPrivatePngStatus': attachment_status,
                                        'repeatReviewStatus': review_status,
                                        'attachmentSha256Unchanged': hashlib.sha256(attachment).hexdigest() == state['attachmentSha256']}
        if store_status != 200 or json.loads(store_body)['id'] != state['storeId'] or attachment_status != 200 or hashlib.sha256(attachment).hexdigest() != state['attachmentSha256'] or review_status != 409:
            raise RuntimeError('Persistence failed for old sessions, file hashes, database or protected CSRF state.')
        proof['persistence'] = {'sqlRestarted': True, 'apiRecreated': True, 'sameOwnedVolumes': True, 'reseeded': False,
                                'reloggedIn': False, 'merchantSessionStatus': store_status, 'adminPrivatePngStatus': attachment_status,
                                'attachmentSha256Unchanged': True, 'oldProtectedCsrfReachedBusinessConflict': review_status == 409}
        stage = 'isolated Production configuration documentation gate'
        require_owned('container', api)
        command(['docker', 'rm', '--force', api])
        config.update({'ASPNETCORE_ENVIRONMENT': 'Production', 'DOTNET_ENVIRONMENT': 'Production', 'Background__Enabled': 'false'})
        env_file(api_config, config)
        base = start_api()
        wait(lambda: request('/api/v1/health/live')[0] == 200, 60, 'isolated Production configuration')
        statuses = {'health': request('/api/v1/health/live')[0], 'session': request('/api/v1/identity/me', state['merchantCookie'])[0],
                    'scalar': request('/scalar/v1')[0], 'openapi': request('/openapi/v1.json')[0]}
        if statuses != {'health': 200, 'session': 200, 'scalar': 404, 'openapi': 404}:
            raise RuntimeError('Isolated configuration gates failed.')
        proof['productionConfigurationProbe'] = {**statuses, 'deployment': False, 'productionMailTested': False}
        proof['status'] = 'Passed'
    except Exception as error:
        proof.update({'failedStage': stage, 'errorType': type(error).__name__})
        candidate = root / 'journey-result.json'
        if candidate.is_file():
            proof['postman'] = json.loads(candidate.read_text())
    finally:
        cleanup = True
        if close_relays is not None:
            try:
                close_relays()
                proof['ownedRelaysStopped'] = True
            except Exception:
                cleanup = False
                proof['ownedRelaysStopped'] = False
        for kind in ['container', 'volume', 'network']:
            for name in reversed(resources[kind]):
                metadata = inspect(kind, name)
                if metadata is None:
                    continue
                if labels(kind, metadata).get(LABEL) != owner:
                    cleanup = False
                    continue
                argv = ['docker', kind, 'rm'] + (['--force'] if kind == 'container' else []) + [name]
                cleanup &= subprocess.run(argv, stdout=log, stderr=log).returncode == 0
        proof['ownedResourcesRemoved'] = cleanup
        log.close()
        output.write_text(json.dumps(proof, indent=2) + '\n')
        print('P09_CLEAN_ROOM_BOOTSTRAP_PROOF=' + json.dumps(proof, separators=(',', ':')))
    return 0 if proof['status'] == 'Passed' and cleanup else 1


if __name__ == '__main__':
    raise SystemExit(main())
