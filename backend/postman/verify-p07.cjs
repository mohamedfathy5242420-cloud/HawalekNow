const fs = require('node:fs');
const vm = require('node:vm');
const assert = require('node:assert/strict');
const collection = JSON.parse(fs.readFileSync('backend/postman/HawalekNow.P07.postman_collection.json', 'utf8'));
const environment = JSON.parse(fs.readFileSync('backend/postman/HawalekNow.P07.Local.postman_environment.json', 'utf8'));
for (const value of environment.values) if (value.type === 'secret') assert.equal(value.value, '');
const script = collection.event.find(value => value.listen === 'prerequest').script.exec.join('\n');
function run(method, base, response = {code: 200, json: () => ({headerName: 'X-CSRF-TOKEN', requestToken: 'fixture-only'})}, error = null) {
  const result = {sent: false, headers: {}};
  vm.runInNewContext(script, {pm: {
    request: {method, headers: {upsert: ({key, value}) => {result.headers[key] = value;}}},
    environment: {get: () => base},
    sendRequest: (request, callback) => {
      result.sent = true;
      assert.equal(request.url, base + '/api/v1/identity/csrf');
      callback(error, response);
    }
  }});
  return result;
}
for (const method of ['POST', 'PUT', 'DELETE', 'PATCH']) assert.equal(run(method, 'https://localhost:7443').headers['X-CSRF-TOKEN'], 'fixture-only');
assert.equal(run('GET', 'https://localhost:7443').sent, false);
for (const base of ['http://localhost:7443', 'https://example.invalid', 'https://localhost.evil.invalid']) assert.throws(() => run('POST', base));
assert.throws(() => run('POST', 'https://localhost:7443', {code: 403}));
assert.throws(() => run('POST', 'https://localhost:7443', null, new Error('fixture')));
const requests = [];
function inspect(item) {
  for (const event of item.event || []) new Function(event.script.exec.join('\n'));
  if (item.request) {
    requests.push(item.request);
    assert.ok(item.request.url.startsWith('{{baseUrl}}/api/v1/'));
    assert.ok(!item.request.url.includes('userId='));
    if (item.request.method === 'GET') assert.equal(item.request.body, undefined);
  }
  for (const child of item.item || []) inspect(child);
}
inspect(collection);
assert.ok(requests.length >= 6);
for (const method of ['PUT', 'DELETE', 'GET']) assert.ok(requests.some(request => request.method === method && request.url.includes('me/favorites/products')));
console.log(`PASS: ${requests.length} P07 requests; script syntax, fresh CSRF, local HTTPS guards, failure rejection and blank secrets. Personal trial Deferred.`);
