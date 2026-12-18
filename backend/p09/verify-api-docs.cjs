'use strict';
const fs = require('node:fs');
const path = require('node:path');
const https = require('node:https');
const crypto = require('node:crypto');
const { execFileSync } = require('node:child_process');
const [base, caPath, output] = process.argv.slice(2);
if (!base || !caPath || !output || fs.existsSync(output)) throw new Error('Require loopback HTTPS, trusted CA and a new output.');
const target = new URL(base);
if (target.protocol !== 'https:' || !['127.0.0.1', 'localhost'].includes(target.hostname)) throw new Error('Use the owned loopback HTTPS API.');
const correlation = 'p09-docs-walkthrough';
const proof = { kind: 'Actual HTTPS API documentation walkthrough',
  sourceHead: execFileSync('git', ['rev-parse', 'HEAD'], { cwd: path.join(__dirname, '../..'), encoding: 'utf8' }).trim(),
  status: 'Failed', tlsCertificateValidation: true, networkRequests: 0, checks: [], personalTrial: 'Deferred', teaching: 'Deferred' };
function check(name, value) {
  proof.checks.push({ name, passed: Boolean(value) });
  if (!value) throw new Error('Documentation check failed');
}
function request(route, method = 'GET') {
  proof.networkRequests++;
  return new Promise((resolve, reject) => {
    const req = https.request(new URL(route, base), { method, ca: fs.readFileSync(caPath), rejectUnauthorized: true,
      headers: { 'X-Correlation-ID': correlation } }, response => {
      const chunks = [];
      let size = 0;
      response.on('data', chunk => {
        size += chunk.length;
        if (size > 8 * 1024 * 1024) req.destroy(new Error('Bounded documentation response exceeded'));
        else chunks.push(chunk);
      });
      response.on('end', () => resolve({ status: response.statusCode, headers: response.headers,
        body: Buffer.concat(chunks).toString('utf8') }));
      response.on('error', reject);
    });
    req.on('error', reject);
    req.setTimeout(15000, () => req.destroy(new Error('Documentation request timeout')));
    req.end();
  });
}
function safeProblem(response, status, code) {
  const body = JSON.parse(response.body);
  return response.status === status && response.headers['content-type']?.startsWith('application/problem+json') &&
    Object.keys(body).sort().join(',') === 'code,correlationId,status,title,type' && body.status === status &&
    body.code === code && body.correlationId === correlation && response.headers['x-correlation-id'] === correlation;
}
(async () => {
  try {
    const health = await request('/api/v1/health/live');
    check('Actual liveness contract', health.status === 200 && health.body === 'Healthy' &&
      health.headers['content-type']?.startsWith('text/plain') && health.headers['cache-control'] === 'no-store');
    const raw = await request('/openapi/v1.json');
    check('Actual OpenAPI over validated HTTPS', raw.status === 200 && raw.headers['content-type']?.startsWith('application/json') &&
      raw.headers['x-correlation-id'] === correlation);
    const document = JSON.parse(raw.body);
    proof.documentSha256 = crypto.createHash('sha256').update(raw.body).digest('hex');
    check('OpenAPI v3.1 fixed v1 document', document.openapi.startsWith('3.1') && document.info.version === 'v1');
    const scheme = document.components.securitySchemes.SessionCookie;
    check('Cookie-only session security scheme', scheme.type === 'apiKey' && scheme.in === 'cookie' &&
      scheme.name === '__Host-HawalekNow.Access' && !document.components.securitySchemes.Bearer && !document.security);
    const operations = [];
    for (const [route, item] of Object.entries(document.paths)) {
      if (!route.startsWith('/api/v1/') || route.includes('_tests')) throw new Error('Unexpected documented route');
      for (const [method, operation] of Object.entries(item)) {
        if (['get', 'post', 'put', 'patch', 'delete', 'head', 'options', 'trace'].includes(method)) operations.push({ route, method, operation });
      }
    }
    proof.paths = Object.keys(document.paths).length;
    proof.operations = operations.length;
    proof.mutations = operations.filter(value => ['post', 'put', 'patch', 'delete'].includes(value.method)).length;
    check('Real nonempty route inventory', proof.paths > 0 && proof.operations > 0 && proof.mutations > 0);
    check('Correlation input on every operation', operations.every(({ operation }) => operation.parameters.some(value =>
      value.in === 'header' && value.name === 'X-Correlation-ID' && value.schema.maxLength === 64)));
    check('Correlation output on every response', operations.every(({ operation }) => Object.values(operation.responses)
      .every(response => response.headers?.['X-Correlation-ID'])));
    check('CSRF on every mutation', operations.filter(value => ['post', 'put', 'patch', 'delete'].includes(value.method))
      .every(({ operation }) => operation.parameters.some(value => value.name === 'X-CSRF-TOKEN' && value.in === 'header' && value.required) &&
        ['400', '403', '429'].every(code => operation.responses[code])));
    const problems = operations.flatMap(({ operation }) => Object.values(operation.responses)
      .map(response => response.content?.['application/problem+json']?.schema).filter(Boolean));
    proof.problemResponses = problems.length;
    check('All problem schemas match the closed runtime contract', problems.length > 0 && problems.every(schema =>
      schema.additionalProperties === false && [...schema.required].sort().join(',') === 'code,correlationId,status,title,type' &&
      Object.keys(schema.properties).sort().join(',') === 'code,correlationId,status,title,type'));
    const operation = (route, method) => document.paths[route]?.[method];
    const protectedCases = [
      ['/api/v1/identity/me', 'authenticated session'], ['/api/v1/admin/reports', 'AdminOnly'],
      ['/api/v1/me/favorites/products', 'VerifiedCustomer'], ['/api/v1/merchants/account', 'VerifiedMerchantSetup'],
      ['/api/v1/merchants/account/publishing-access', 'ApprovedMerchant']
    ];
    check('Actual authorization policy metadata', protectedCases.every(([route, policy]) =>
      operation(route, 'get')?.security?.some(value => Array.isArray(value.SessionCookie)) && operation(route, 'get').description.includes(policy)));
    check('Public and AllowAnonymous operations remain public', [['/api/v1/health/live', 'get'], ['/api/v1/search', 'get'],
      ['/api/v1/identity/customers/register', 'post'], ['/api/v1/identity/login', 'post'], ['/api/v1/identity/refresh', 'post']]
      .every(([route, method]) => operation(route, method) && !operation(route, method).security?.length));
    check('Login JSON request and 204 contract', operation('/api/v1/identity/login', 'post')?.requestBody?.content?.['application/json'] &&
      operation('/api/v1/identity/login', 'post').responses['204']);
    check('Report multipart input contract', operation('/api/v1/reports/products/{id}', 'post')?.requestBody?.content?.['multipart/form-data']);
    check('Private PNG response contract', operation('/api/v1/admin/reports/{id}/attachment', 'get')?.responses?.['200']?.content?.['image/png']?.schema?.format === 'binary');
    check('Explicit analytics event contract', operation('/api/v1/analytics/events', 'post')?.requestBody?.content?.['application/json'] &&
      operation('/api/v1/analytics/events', 'post').responses['204']);
    const scalar = await request('/scalar/v1');
    check('Actual Scalar HTML', scalar.status === 200 && scalar.headers['content-type']?.startsWith('text/html') && scalar.body.includes('HawalekNow API'));
    check('Actual safe 404 contract', safeProblem(await request('/api/v1/p09-docs-missing'), 404, 'resource.not_found'));
    const method = await request('/api/v1/health/live', 'POST');
    check('Actual safe 405 contract and Allow', safeProblem(method, 405, 'request.method_not_allowed') && method.headers.allow?.includes('GET'));
    proof.status = 'Passed';
  } catch (error) {
    proof.errorType = error.name;
    process.exitCode = 1;
  } finally {
    fs.writeFileSync(output, JSON.stringify(proof, null, 2) + '\n', { mode: 0o600, flag: 'wx' });
    console.log(`P09 documentation walkthrough: ${proof.status}; checks=${proof.checks.length}; operations=${proof.operations || 0}`);
  }
})();
