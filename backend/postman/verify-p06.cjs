const fs = require('node:fs');
const vm = require('node:vm');
const assert = require('node:assert/strict');
const collection = JSON.parse(fs.readFileSync('backend/postman/HawalekNow.P06.postman_collection.json', 'utf8'));
const environment = JSON.parse(fs.readFileSync('backend/postman/HawalekNow.P06.Local.postman_environment.json', 'utf8'));
for (const v of environment.values) if (v.type === 'secret') assert.equal(v.value, '');
const script = collection.event.find(e => e.listen === 'prerequest').script.exec.join('\n');
function run(method, base) {
  let sent = false;
  const headers = {};
  vm.runInNewContext(script, { pm: {
    request: { method, headers: { upsert: ({key,value}) => { headers[key]=value; } } },
    environment: { get: () => base },
    sendRequest: (r, callback) => {
      assert.equal(r.url, base+'/api/v1/identity/csrf');
      sent=true;
      callback(null,{code:200,json:()=>({headerName:'X-CSRF-TOKEN',requestToken:'fixture-only-token'})});
    }
  }});
  return {sent,headers};
}
assert.equal(run('PUT','https://localhost:7443').headers['X-CSRF-TOKEN'],'fixture-only-token');
assert.equal(run('GET','https://localhost:7443').sent,false);
assert.throws(()=>run('PUT','http://localhost:7443'));
assert.throws(()=>run('PUT','https://example.invalid'));
let count=0;
function inspect(item) {
  for(const e of item.event||[]) new Function(e.script.exec.join('\n'));
  if(item.request) {
    count++;
    assert.ok(item.request.url.startsWith('{{baseUrl}}/api/v1/'));
    if(item.request.method==='GET') assert.equal(item.request.body,undefined);
  }
  for(const child of item.item||[]) inspect(child);
}
inspect(collection);
assert.equal(count,9);
assert.ok(collection.item[0].item.some(i=>i.request.url.includes('sort=Nearest')));
assert.ok(collection.item[0].item.some(i=>i.request.url.includes('pageSize=51')));
assert.ok(collection.item[1].item.some(i=>i.request.method==='PUT'&&i.request.body.raw.includes('{{settingsRowVersion}}')));
console.log('PASS:9 P06 requests; script syntax, mocked fresh CSRF, local HTTPS guards and blank secrets. Personal trial Deferred.');
