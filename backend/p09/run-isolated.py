#!/usr/bin/env python3
"""Run the real P09 Postman journey against newly owned Linux Docker resources.

Requires the reviewed SDK, npm ci, a Release build and the pinned SQL/FTS image.
Never accepts an application connection string or reuses an existing database.
"""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import secrets
import shutil
import socket
import ssl
import struct
import subprocess
import tempfile
import time
import urllib.request
import uuid
import zlib

ROOT = Path(__file__).resolve().parents[2]
MAIL_IMAGE = 'axllent/mailpit:v1.31.6@sha256:23fe39e81bde596a918000b3135c0f85dc8bb4c9ea6be274b051143f3e300387'


def main():
    os.umask(0o077)
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--output', required=True)
    parser.add_argument('--sql-image', default='hawaleknow/sql-fts:p06-tests')
    args = parser.parse_args()
    if os.name != 'posix':
        raise RuntimeError('This isolated bootstrap requires Linux Docker; local Windows Docker is not assumed available.')
    output = Path(args.output).resolve()
    if output.exists():
        raise RuntimeError('Evidence output must be new; preserve earlier attempts separately.')
    run_id = uuid.uuid4().hex
    owner = 'p09-' + run_id
    temporary = Path(tempfile.mkdtemp(prefix='HN_P09_Journey_')).resolve()
    os.chmod(temporary, 0o700)
    containers = []
    api = None
    stage = 'prerequisites'
    proof = {'schema': 1, 'kind': 'Actual Postman v2.1 run', 'status': 'Failed',
             'sourceHead': subprocess.check_output(['git', 'rev-parse', 'HEAD'], cwd=ROOT, text=True).strip(),
             'environment': 'Linux Docker SQL/FTS + Mailpit, standalone Program/Kestrel HTTPS; generated test secrets',
             'runtime': '10.0.16', 'personalTrial': 'Deferred', 'teaching': 'Deferred'}
    private_log = (temporary / 'process.log').open('w')

    def command(argv, env=None, capture=False):
        result = subprocess.run(argv, cwd=ROOT, env=env, text=True,
                                stdout=subprocess.PIPE if capture else private_log, stderr=private_log)
        if result.returncode:
            proof['commandFailure'] = {'program': Path(argv[0]).name, 'exitCode': result.returncode}
            raise RuntimeError('An isolated command failed at ' + stage)
        return result.stdout.strip() if capture else None

    def container(name, image, options):
        containers.append(name)
        command(['docker', 'run', '--detach', '--name', name, '--label', 'io.hawaleknow.p09-owner=' + owner, *options, image])

    def port(name, internal):
        data = json.loads(command(['docker', 'inspect', name], capture=True))[0]
        return data['NetworkSettings']['Ports'][str(internal) + '/tcp'][0]['HostPort']

    def wait(check, seconds, label):
        deadline = time.monotonic() + seconds
        while time.monotonic() < deadline:
            try:
                if check():
                    return
            except (OSError, ValueError):
                pass
            time.sleep(1)
        raise RuntimeError('Readiness budget exhausted: ' + label)

    try:
        if command(['dotnet', '--version'], capture=True) != '10.0.405':
            raise RuntimeError('Select the pinned SDK in this child environment.')
        runtimes = command(['dotnet', '--list-runtimes'], capture=True)
        if not all(re.search(r'^' + name + r' 10\.0\.16 ', runtimes, re.M) for name in ['Microsoft.NETCore.App', 'Microsoft.AspNetCore.App']):
            raise RuntimeError('Patched runtimes unavailable.')
        if not (ROOT / 'backend/p09/node_modules/postman-cli').is_dir():
            raise RuntimeError('Run npm ci --ignore-scripts in backend/p09 first.')
        stage = 'services'
        password = 'P09!' + secrets.token_hex(24)
        sql = owner + '-sql'
        mail = owner + '-mail'
        container(sql, args.sql_image, ['--env', 'ACCEPT_EULA=Y', '--env', 'MSSQL_PID=EnterpriseDeveloper',
                                      '--env', 'MSSQL_MEMORY_LIMIT_MB=2048', '--env', 'MSSQL_SA_PASSWORD=' + password,
                                      '--publish', '127.0.0.1::1433'])
        container(mail, MAIL_IMAGE, ['--env', 'MP_DISABLE_VERSION_CHECK=true', '--env', 'MP_BLOCK_REMOTE_CSS_AND_FONTS=true',
                                    '--env', 'MP_SMTP_DISABLE_RDNS=true', '--publish', '127.0.0.1::1025', '--publish', '127.0.0.1::8025'])
        sql_port = port(sql, 1433)
        mail_url = 'http://127.0.0.1:' + port(mail, 8025)
        sql_env = os.environ.copy()
        sql_env['SQLCMDPASSWORD'] = password

        def sql_ready():
            return subprocess.run(['docker', 'exec', '--env', 'SQLCMDPASSWORD', sql, '/opt/mssql-tools18/bin/sqlcmd',
                                   '-S', 'localhost', '-U', 'sa', '-C', '-b', '-l', '2', '-Q', 'SELECT 1'],
                                  env=sql_env, stdout=private_log, stderr=private_log).returncode == 0

        wait(sql_ready, 120, 'SQL')
        wait(lambda: urllib.request.urlopen(mail_url + '/readyz', timeout=2).status == 200, 30, 'Mailpit')
        stage = 'migrations and explicit CLI seed'
        env = os.environ.copy()
        database = 'HN_P09_Journey_' + run_id
        env.update({'ASPNETCORE_ENVIRONMENT': 'Development', 'DOTNET_ENVIRONMENT': 'Development',
                    'ConnectionStrings__Application': f'Server=127.0.0.1,{sql_port};Database={database};User ID=sa;Password={password};Encrypt=True;TrustServerCertificate=True',
                    'Identity__IdentifierKey': secrets.token_urlsafe(32), 'Identity__OtpKey': secrets.token_urlsafe(32),
                    'Background__Enabled': 'true', 'Email__SmtpHost': '127.0.0.1', 'Email__SmtpPort': port(mail, 1025),
                    'Jwt__Issuer': owner, 'Jwt__Audience': owner + '-client',
                    'Security__KeyRingPath': str(temporary / 'keys'), 'FileStorage__Root': str(temporary / 'files')})
        # Production settings require ordinary Base64, not URL-safe Base64.
        import base64
        for key in ['Identity__IdentifierKey', 'Identity__OtpKey', 'Jwt__SigningKey', 'Outbox__EncryptionKey']:
            env[key] = base64.b64encode(secrets.token_bytes(32)).decode()
        for folder in ['keys', 'files']:
            (temporary / folder).mkdir(mode=0o700)
        admin_password = 'Journey!9a' + secrets.token_hex(16)
        env.update({'Identity__AdminSeed__Username': 'p09admin', 'Identity__AdminSeed__Email': 'admin@p09.example',
                    'Identity__AdminSeed__Password': admin_password})
        command(['dotnet', 'tool', 'restore'], env)
        command(['dotnet', 'tool', 'run', 'dotnet-ef', 'database', 'update', '--project',
                 'backend/src/HawalekNow.Infrastructure', '--configuration', 'Release', '--no-build'], env)
        migration_count = command(['docker', 'exec', '--env', 'SQLCMDPASSWORD', sql, '/opt/mssql-tools18/bin/sqlcmd',
                                   '-S', 'localhost', '-U', 'sa', '-C', '-b', '-h', '-1', '-W', '-d', database,
                                   '-Q', 'SET NOCOUNT ON; SELECT COUNT(*) FROM operations.__EFMigrationsHistory'], sql_env, capture=True)
        if not migration_count.isdigit() or int(migration_count) != 33:
            raise RuntimeError('The complete expected migration history was not applied.')
        proof['migrationCount'] = int(migration_count)
        dll = str(ROOT / 'backend/src/HawalekNow.Api/bin/Release/net10.0/HawalekNow.Api.dll')
        stage = 'explicit reference-data CLI seed'
        command(['dotnet', dll, '--seed-reference-data'], env)
        stage = 'explicit Admin CLI seed'
        command(['dotnet', dll, '--seed-admin'], env)
        stage = 'trusted HTTPS API startup'
        cert = temporary / 'ca.pem'
        key_file = temporary / 'server.key'
        command(['openssl', 'req', '-x509', '-newkey', 'rsa:2048', '-nodes', '-keyout', str(key_file), '-out', str(cert),
                 '-days', '2', '-subj', '/CN=localhost', '-addext', 'subjectAltName=DNS:localhost,IP:127.0.0.1',
                 '-addext', 'extendedKeyUsage=serverAuth'])
        env['P09_CERT_PASSWORD'] = secrets.token_hex(24)
        pfx = temporary / 'server.pfx'
        command(['openssl', 'pkcs12', '-export', '-out', str(pfx), '-inkey', str(key_file), '-in', str(cert),
                 '-passout', 'env:P09_CERT_PASSWORD'], env)
        for path in [cert, key_file, pfx]:
            os.chmod(path, 0o600)
        with socket.socket() as listener:
            listener.bind(('127.0.0.1', 0))
            api_port = listener.getsockname()[1]
        base = 'https://127.0.0.1:' + str(api_port)
        env.update({'ASPNETCORE_URLS': base, 'ASPNETCORE_Kestrel__Certificates__Default__Path': str(pfx),
                    'ASPNETCORE_Kestrel__Certificates__Default__Password': env['P09_CERT_PASSWORD']})
        api = subprocess.Popen(['dotnet', dll], cwd=ROOT, env=env, stdout=private_log, stderr=private_log)
        tls = ssl.create_default_context(cafile=str(cert))
        wait(lambda: urllib.request.urlopen(base + '/api/v1/health/live', context=tls, timeout=3).status == 200, 60, 'HTTPS API')
        stage = 'actual HTTPS documentation walkthrough'
        documentation = temporary / 'documentation.json'
        command(['node', 'backend/p09/verify-api-docs.cjs', base, str(cert), str(documentation)])
        proof['documentation'] = json.loads(documentation.read_text())
        stage = 'real Postman collection'
        # A generated 16x16 opaque RGB PNG, no third-party image/license or private source media.
        def chunk(kind, data):
            return struct.pack('!I', len(data)) + kind + data + struct.pack('!I', zlib.crc32(kind + data))
        png = b'\x89PNG\r\n\x1a\n' + chunk(b'IHDR', struct.pack('!2I5B', 16, 16, 8, 2, 0, 0, 0))
        png += chunk(b'IDAT', zlib.compress((b'\0' + b'\x30\x80\xc0' * 16) * 16)) + chunk(b'IEND', b'')
        (temporary / 'fixture.png').write_bytes(png)
        runtime_env = {'baseUrl': base, 'mailpitUrl': mail_url, 'adminEmail': 'admin@p09.example',
                       'adminPassword': admin_password, 'testPassword': 'Journey!9a' + secrets.token_hex(16),
                       'runId': run_id[:12], 'fixturePath': str(temporary / 'fixture.png')}
        configuration = temporary / 'environment.json'
        configuration.write_text(json.dumps({'values': [{'key': k, 'value': v, 'enabled': True} for k, v in runtime_env.items()]}))
        os.chmod(configuration, 0o600)
        safe_result = temporary / 'result.json'
        command(['node', 'backend/p09/run-collection.cjs', str(configuration), str(cert), str(safe_result)])
        proof['postman'] = json.loads(safe_result.read_text())
        if proof['postman']['status'] != 'Passed':
            raise RuntimeError('Postman journey failed; see sanitized assertion evidence.')
        proof.update({'status': 'Passed', 'tlsCertificateValidation': True, 'database': 'new fixture-owned database',
                      'sqlImage': args.sql_image, 'mailpitImage': MAIL_IMAGE, 'bootstrap': '33 migrations, explicit reference seed and Admin CLI; HTTP registration/OTP for business accounts'})
    except Exception as error:
        # Never serialize process output, configuration, messages, cookies, OTPs or exception text.
        proof.update({'failedStage': stage, 'errorType': type(error).__name__})
        candidate = temporary / 'result.json'
        if candidate.is_file():
            proof['postman'] = json.loads(candidate.read_text())
        documentation = temporary / 'documentation.json'
        if documentation.is_file():
            proof['documentation'] = json.loads(documentation.read_text())
    finally:
        if api is not None:
            api.terminate()
            try:
                api.wait(timeout=20)
            except subprocess.TimeoutExpired:
                api.kill()
                api.wait(timeout=5)
        cleanup = True
        for name in reversed(containers):
            inspected = subprocess.run(['docker', 'inspect', name], text=True, stdout=subprocess.PIPE, stderr=private_log)
            if inspected.returncode == 0:
                metadata = json.loads(inspected.stdout)[0]
                if metadata['Config']['Labels'].get('io.hawaleknow.p09-owner') != owner:
                    cleanup = False
                    continue
                cleanup &= subprocess.run(['docker', 'rm', '--force', name], stdout=private_log, stderr=private_log).returncode == 0
        proof['ownedContainersRemoved'] = cleanup
        private_log.close()
        # Exact newly created task directory only, never repository/app data or general Docker cleanup.
        if temporary.parent == Path(tempfile.gettempdir()).resolve() and re.fullmatch(r'HN_P09_Journey_[A-Za-z0-9_]+', temporary.name) and not temporary.is_symlink():
            shutil.rmtree(temporary)
        else:
            raise RuntimeError('Refusing temporary cleanup outside owned path.')
        output.parent.mkdir(parents=True, exist_ok=True)
        output.write_text(json.dumps(proof, indent=2) + '\n')
        print('P09_JOURNEY_PROOF=' + json.dumps(proof, separators=(',', ':')))
        print('P09 real journey: ' + proof['status'] + '; stage=' + stage + '; owned cleanup=' + str(cleanup))
    return 0 if proof['status'] == 'Passed' and proof['ownedContainersRemoved'] else 1


if __name__ == '__main__':
    raise SystemExit(main())
