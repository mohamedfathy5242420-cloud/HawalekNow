'use strict';
// The official CLI's raw JSON contains credentials. Keep it private and emit a whitelist only.
const fs = require('node:fs');
const path = require('node:path');
const { spawnSync } = require('node:child_process');
const [environment, ca, output] = process.argv.slice(2);
if (!environment || !ca || !output || fs.existsSync(output)) throw new Error('Require new output and protected environment/CA paths.');
const raw = path.join(path.dirname(environment), 'private-postman-result.json');
const env = { ...process.env };
delete env.POSTMAN_API_KEY;
const execution = spawnSync(process.execPath, [path.join(__dirname, 'node_modules/postman-cli/bin/postman.js'),
  'collection', 'run', path.join(__dirname, '../postman/HawalekNow.P09.postman_collection.json'),
  '-e', environment, '--ssl-extra-ca-certs', ca, '--timeout-request', '15000', '--timeout-script', '130000',
  '--timeout', '600000', '--bail', '--ignore-redirects', '--delay-request', '100',
  '--no-report-events', '--reporters', 'json', '--reporter-json-export', raw,
  '--working-dir', path.dirname(environment), '--silent'],
  { env, stdio: 'ignore', timeout: 630000 });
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
console.log(`P09 actual Postman: ${result.status}; requests=${stats.executedRequests?.executed || 0}; assertions=${stats.tests?.executed || 0}; failures=${failures.length}`);
process.exitCode = passed ? 0 : 1;
