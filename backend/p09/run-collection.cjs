'use strict';
// The official CLI's raw JSON contains credentials. Keep it private and emit a whitelist only.
const fs = require('node:fs');
const path = require('node:path');
const { spawnSync } = require('node:child_process');
const crypto = require('node:crypto');
const [environment, ca, output, persistenceOutput] = process.argv.slice(2);
if (!environment || !ca || !output || fs.existsSync(output)) throw new Error('Require new output and protected environment/CA paths.');
if (persistenceOutput && (path.dirname(path.resolve(persistenceOutput)) !== path.dirname(path.resolve(environment)) || fs.existsSync(persistenceOutput))) {
  throw new Error('Persistence state must be a new file in the protected runtime directory.');
}
const raw = path.join(path.dirname(environment), 'private-postman-result.json');
const jar = path.join(path.dirname(environment), 'private-postman-cookies.json');
const env = { ...process.env };
delete env.POSTMAN_API_KEY;
const args = [path.join(__dirname, 'node_modules/postman-cli/bin/postman.js'),
  'collection', 'run', path.join(__dirname, '../postman/HawalekNow.P09.postman_collection.json'),
  '-e', environment, '--ssl-extra-ca-certs', ca, '--timeout-request', '15000', '--timeout-script', '130000',
  '--timeout', '600000', '--bail', '--ignore-redirects', '--delay-request', '100',
  '--no-report-events', '--reporters', 'json', '--reporter-json-export', raw,
  '--working-dir', path.dirname(environment), '--silent'];
if (persistenceOutput) args.push('--export-cookie-jar', jar);
const execution = spawnSync(process.execPath, args, { env, stdio: 'ignore', timeout: 630000 });
const summary = fs.existsSync(raw) ? JSON.parse(fs.readFileSync(raw, 'utf8')) : {};
const run = summary.run || {};
const stats = run.summary || {};
const samples = (run.executions || []).map(e => ({ name: e.requestExecuted?.name || 'request',
  status: e.response?.code || 0, durationMs: e.response?.responseTime || 0,
  assertions: (e.tests || []).map(a => ({ name: a.name, passed: a.status === 'passed', skipped: a.status === 'skipped' })),
  executionErrors: (e.errors || []).length }));
const failures = samples.flatMap(s => s.assertions.filter(a => !a.passed).map(a => ({ request: s.name, assertion: a.name })));
const expectedNames = require('../postman/HawalekNow.P09.postman_collection.json').item.map(i => i.name);
const expected = expectedNames.length;
const allRequestsExecuted = expectedNames.every(name => samples.some(s => s.name === name));
const passed = execution.status === 0 && !run.runError && failures.length === 0 &&
  stats.executedRequests?.executed >= expected && stats.executedRequests?.errors === 0 &&
  stats.prerequestScripts?.errors === 0 && stats.postresponseScripts?.errors === 0 &&
  stats.tests?.executed > 150 && stats.tests?.failed === 0 && stats.tests?.skipped === 0 &&
  allRequestsExecuted && samples.length >= expected && samples.every(s => s.executionErrors === 0 && s.assertions.length > 0 && s.assertions.every(a => a.passed && !a.skipped));
const result = { status: passed ? 'Passed' : 'Failed', runner: 'Postman CLI 1.99.0',
  cliExitCode: execution.status, allRequestsExecuted, distinctRequests: new Set(samples.map(s => s.name)).size,
  expectedRequests: expected, requests: stats.executedRequests || {}, assertions: stats.tests || {},
  prerequestScripts: stats.prerequestScripts || {}, testScripts: stats.postresponseScripts || {}, failures, samples,
  durationMs: run.meta?.duration ?? null };
fs.writeFileSync(output, JSON.stringify(result, null, 2) + '\n', { mode: 0o600 });
if (passed && persistenceOutput) {
  const executions = run.executions;
  const find = name => executions.find(e => e.requestExecuted?.name === name);
  const latestLogin = role => executions.filter(e => e.requestExecuted?.name?.startsWith('Login ' + role)).at(-1);
  const headers = object => (object?.headers || []).filter(h => !h.disabled);
  const body = execution => {
    const response = execution?.response;
    const text = response?.stream?.data ? Buffer.from(response.stream.data).toString('utf8') : response?.body;
    return JSON.parse(text);
  };
  const fromLogin = execution => headers(execution?.response).filter(h => h.key.toLowerCase() === 'set-cookie')
    .map(h => h.value.split(';', 1)[0]).filter(c => /^__Host-HawalekNow\.(Access|Refresh)=/.test(c)).join('; ');
  const cookies = JSON.parse(fs.readFileSync(jar, 'utf8')).cookies;
  const csrfCookie = cookies.find(c => c.key === '__Host-HawalekNow.Csrf');
  const review = find('Repeat final decision conflicts');
  const csrf = headers(review?.requestExecuted).find(h => h.key.toLowerCase() === 'x-csrf-token')?.value;
  const adminCookie = fromLogin(latestLogin('admin'));
  const merchantLogin = executions.filter(e => e.requestExecuted?.name?.startsWith('Login merchant checks final counts')).at(-1);
  const merchantCookie = fromLogin(merchantLogin);
  if (!csrfCookie || !csrf || !adminCookie || !merchantCookie) throw new Error('Private persistence cookie/CSRF metadata unavailable.');
  const attachment = find('Admin downloads private PNG').response.stream.data;
  const state = {
    storeId: body(find('Create Pending store privately')).id,
    reportId: body(find('Create product report with private attachment')).id,
    reportVersion: body(find('Resolve reviewed report and enqueue merchant notice')).rowVersion,
    adminCookie: adminCookie + '; ' + csrfCookie.key + '=' + csrfCookie.value,
    merchantCookie,
    adminCsrf: csrf,
    attachmentSha256: crypto.createHash('sha256').update(Buffer.from(attachment)).digest('hex')
  };
  fs.writeFileSync(persistenceOutput, JSON.stringify(state), { mode: 0o600, flag: 'wx' });
}
console.log(`P09 actual Postman: ${result.status}; requests=${stats.executedRequests?.executed || 0}; assertions=${stats.tests?.executed || 0}; failures=${failures.length}`);
process.exitCode = passed ? 0 : 1;
