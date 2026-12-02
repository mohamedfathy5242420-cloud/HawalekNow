const fs = require('node:fs');
const vm = require('node:vm');
const assert = require('node:assert/strict');
const collection = JSON.parse(fs.readFileSync('backend/postman/HawalekNow.P05.postman_collection.json', 'utf8'));
const environment = JSON.parse(fs.readFileSync('backend/postman/HawalekNow.P05.Local.postman_environment.json', 'utf8'));
for (const variable of environment.values) if (variable.type === 'secret') assert.equal(variable.value, '');
const pre = collection.event.find(event => event.listen === 'prerequest').script.exec.join('\n');
function preflight(method, base) {
  let sent = false; const headers = {};
  vm.runInNewContext(pre, { pm: {
    request: { method, headers: { upsert: ({ key, value }) => { headers[key] = value; } } },
    environment: { get: key => key === 'baseUrl' ? base : undefined },
    sendRequest: (request, callback) => {
      assert.equal(request.url, base + '/api/v1/identity/csrf'); assert.equal(request.method, 'GET'); sent = true;
      callback(null, { code: 200, json: () => ({ headerName: 'X-CSRF-TOKEN', requestToken: 'fixture-only-token' }) });
    }
  } });
  return { sent, headers };
}
assert.equal(preflight('POST', 'https://localhost:7443').headers['X-CSRF-TOKEN'], 'fixture-only-token');
assert.equal(preflight('PUT', 'https://127.0.0.1:7443').sent, true);
assert.equal(preflight('GET', 'https://localhost:7443').sent, false);
assert.throws(() => preflight('POST', 'http://localhost:7443'));
assert.throws(() => preflight('POST', 'https://example.invalid'));
let count = 0;
function inspect(item) {
  for (const event of item.event || []) new Function(event.script.exec.join('\n'));
  if (item.request) { count++; assert.ok(item.request.url.startsWith('{{baseUrl}}/api/v1/')); }
  for (const nested of item.item || []) inspect(nested);
}
inspect(collection);
const ownList = collection.item.find(item => item.name.startsWith('S03')).item.find(item => item.request.method === 'GET' && item.request.url.includes('/stores/{{storeId}}/products?'));
assert.ok(ownList, 'Owner product list must accompany the management API');
assert.equal(ownList.request.url, '{{baseUrl}}/api/v1/merchants/stores/{{storeId}}/products?page=1&pageSize=20');
assert.equal(ownList.request.body, undefined);
assert.equal(ownList.request.header.some(header => header.key.toLowerCase() === 'x-csrf-token'), false);
const images = collection.item.find(item => item.name.startsWith('S06'));
assert.ok(images, 'Image requests must accompany the implemented upload API');
assert.equal(images.item.length, 5);
const upload = images.item.find(item => item.request.method === 'POST').request;
assert.equal(upload.body.mode, 'formdata');
assert.deepEqual(upload.body.formdata.map(item => [item.key, item.type]), [['rowVersion', 'text'], ['file', 'file']]);
assert.equal(upload.header.some(header => header.key.toLowerCase() === 'content-type'), false, 'Postman must generate the multipart boundary');
assert.equal(environment.values.find(item => item.key === 'imageVariant').value, 'display');
const admin = collection.item.find(item => item.name.startsWith('S09'));
assert.ok(admin, 'Admin controls must accompany S09');
assert.equal(admin.item.length, 17);
const adminUpload = admin.item.find(item => item.request.body?.mode === 'formdata').request;
assert.deepEqual(adminUpload.body.formdata.map(item => [item.key, item.type]), [['rowVersion', 'text'], ['reason', 'text'], ['file', 'file']]);
assert.equal(adminUpload.header.some(header => header.key.toLowerCase() === 'content-type'), false);
assert.equal(environment.values.find(item => item.key === 'adminPassword').value, '');
console.log(`PASS: ${count} Postman requests; script syntax, fresh-CSRF callback wiring, trusted local HTTPS guards and empty secret defaults. Mocked script execution only; no network or personal Postman trial.`);
