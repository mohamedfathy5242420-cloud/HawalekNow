const fs = require('node:fs');
const vm = require('node:vm');
const assert = require('node:assert/strict');
const collection = JSON.parse(fs.readFileSync('backend/postman/HawalekNow.P08.postman_collection.json', 'utf8'));
const environment = JSON.parse(fs.readFileSync('backend/postman/HawalekNow.P08.Local.postman_environment.json', 'utf8'));
for (const value of environment.values) if (value.type === 'secret') assert.equal(value.value, '');
const script = collection.event.find(value => value.listen === 'prerequest').script.exec.join('\n');
function run(method, base = 'https://localhost:7443', trace = 'safe-trace', response = {code: 200, json: () => ({headerName: 'X-CSRF-TOKEN', requestToken: 'fixture-only'})}, error = null) {
  const result = {sent: false, headers: {}};
  vm.runInNewContext(script, {pm: {
    request: {method, headers: {upsert: ({key, value}) => {result.headers[key] = value;}}},
    environment: {get: key => key === 'baseUrl' ? base : trace},
    sendRequest: (request, callback) => {
      result.sent = true;
      assert.equal(request.url, base + '/api/v1/identity/csrf');
      callback(error, response);
    }
  }});
  return result;
}
for (const method of ['POST','PUT','DELETE','PATCH']) {
  const result = run(method);
  assert.equal(result.headers['X-CSRF-TOKEN'], 'fixture-only');
  assert.equal(result.headers['X-Correlation-ID'], 'safe-trace');
}
assert.equal(run('GET').sent, false);
assert.equal(run('GET', 'https://127.0.0.1:7443').headers['X-Correlation-ID'], 'safe-trace');
for (const base of ['http://localhost:7443','https://example.invalid','https://localhost.evil.invalid','https://localhost:7443/path','https://localhost:7443\n'])
  for (const method of ['GET','POST']) assert.throws(() => run(method, base));
for (const trace of ['', 'x'.repeat(65), 'private value', 'safe\n', 'أثر']) assert.throws(() => run('POST', undefined, trace));
assert.throws(() => run('POST', undefined, undefined, {code: 403}));
assert.throws(() => run('POST', undefined, undefined, null, new Error('fixture')));
assert.throws(() => run('POST', undefined, undefined, {code: 200, json: () => ({headerName: 'wrong', requestToken: 'fixture'})}));
const requests = [];
const items = [];
function inspect(item) {
  for (const event of item.event || []) new Function(event.script.exec.join('\n'));
  if (item.request) {
    requests.push(item.request);
    items.push(item);
    assert.ok(item.request.url.startsWith('{{baseUrl}}/api/v1/'));
    assert.ok(!item.request.url.includes('userId='));
    if (item.request.method === 'GET') assert.equal(item.request.body, undefined);
    if (item.request.url.endsWith('analytics/events')) {
      const body = JSON.parse(item.request.body.raw);
      assert.deepEqual(Object.keys(body).sort(), ['eventId','eventType','targetId','targetType']);
      assert.ok(['SearchImpression','ProductView','StoreView','Phone','WhatsApp'].includes(body.eventType));
      assert.ok(!/Directions|Save/.test(body.eventType));
    }
  }
  for (const child of item.item || []) inspect(child);
}
inspect(collection);
assert.equal(requests.length, 28);
const confirmation = requests.findIndex(request => request.url.endsWith('/identity/email/request'));
assert.ok(confirmation > requests.findIndex(request => request.url.endsWith('/identity/customers/register')));
assert.ok(confirmation < requests.findIndex(request => request.url.endsWith('/identity/email/verify')));
assert.deepEqual(JSON.parse(requests[confirmation].body.raw), {accountType: 'Customer', email: '{{customerEmail}}'});
for (const path of ['analytics/visitor','me/analytics/stores/{{storeId}}','admin/operations','admin/operations/outbox?state=Failed&page=1&pageSize=20'])
  assert.ok(requests.some(request => request.method === 'GET' && request.url.endsWith(path)));
const replay = items.find(item => item.name === 'Replay the identical product view');
assert.equal(replay.event.some(event => event.listen === 'prerequest'), false);
const fresh = items.find(item => item.name === 'Distinct view inside30 minutes');
assert.ok(fresh.event.some(event => event.listen === 'prerequest'));
const retry = requests.find(request => request.url.endsWith('admin/operations/outbox/{{messageId}}/retry'));
assert.equal(retry.method, 'POST');
assert.deepEqual(Object.keys(JSON.parse(retry.body.raw)).sort(), ['reason','rowVersion']);
assert.equal(JSON.parse(retry.body.raw).rowVersion, '{{messageRowVersion}}');
console.log(`PASS: ${requests.length} P08 requests, script syntax, local HTTPS/correlation guards, fresh CSRF, no identity fields, replay/fresh IDs and blank secrets. Structural/mock verification only; personal trial Deferred.`);
