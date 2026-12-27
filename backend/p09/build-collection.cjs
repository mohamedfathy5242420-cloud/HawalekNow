'use strict';
// The generated v2.1 JSON is the importable, executable deliverable.
const fs = require('node:fs');
const path = require('node:path');
const event = (listen, source) => ({ listen, script: { type: 'text/javascript', exec: source.split('\n') } });
const items = [];
const logins = new Map();
const read = name => `pm.environment.set('${name}Id', pm.response.json().id);`;
const version = name => `pm.environment.set('${name}Version', pm.response.json().rowVersion);`;
function request(name, method, route, status, body, script = '', options = {}) {
  const req = { method, header: [{ key: 'X-Correlation-ID', value: 'p09-{{runId}}' }],
    url: (options.mail ? '{{mailpitUrl}}' : '{{baseUrl}}/api/v1') + route };
  if (body !== undefined) {
    if (options.form) req.body = { mode: 'formdata', formdata: Object.entries(body).map(([key, value]) =>
      key === 'File' ? { key, type: 'file', src: value } : { key, type: 'text', value: String(value) }) };
    else {
      req.header.push({ key: 'Content-Type', value: 'application/json' });
      req.body = { mode: 'raw', raw: JSON.stringify(body, null, 2), options: { raw: { language: 'json' } } };
    }
  }
  let test = `pm.test('Expected HTTP ${status}', () => pm.response.to.have.status(${status}));`;
  if (!options.mail) test += `\npm.test('Correlation returned', () => pm.expect(pm.response.headers.get('X-Correlation-ID')).to.eql('p09-' + pm.environment.get('runId')));`;
  if (status >= 400) test += `\npm.test('Safe ProblemDetails', () => { const p = pm.response.json(); pm.expect(p.status).to.eql(${status}); pm.expect(p).to.have.property('correlationId'); pm.expect(p).to.have.property('code'); pm.expect(p).not.to.have.property('errors'); pm.expect(p).not.to.have.property('stackTrace'); });`;
  const value = { name, request: req, event: [event('test', test + '\n' + script)] };
  items.push(value);
}
function login(role, label = role) {
  const ordinal = (logins.get(role) || 0) + 1;
  logins.set(role, ordinal);
  request('Login ' + label + ' (' + ordinal + ')', 'POST', '/identity/login', 204,
    { accountType: role === 'admin' ? 'Admin' : role === 'customer' ? 'Customer' : 'Merchant',
      identifier: role === 'admin' ? '{{adminEmail}}' : `${role}-{{runId}}@p09.example`,
      password: role === 'admin' ? '{{adminPassword}}' : '{{testPassword}}' },
    "pm.test('Secure session cookies', () => { const h = pm.response.headers.all().filter(x => x.key.toLowerCase() === 'set-cookie'); pm.expect(h.some(x => x.value.includes('__Host-HawalekNow.Access=') && /secure/i.test(x.value) && /httponly/i.test(x.value))).to.eql(true); });");
}
function register(role) {
  request('Register ' + role, 'POST', `/identity/${role === 'customer' ? 'customers' : 'merchants'}/register`, 204,
    { username: `${role}_{{runId}}`, email: `${role}-{{runId}}@p09.example`, password: '{{testPassword}}', acceptTerms: true });
}
function mail(role, notification = false) {
  const label = notification ? 'Wait for resolved report email' : 'Wait for ' + role + ' verification email';
  const find = notification ? "m.Subject.includes('report') || m.Subject.includes('Report')" : "m.Subject === 'HawalekNow verification code'";
  request(label, 'GET', '/api/v1/messages?limit=100', 200, undefined, `
const address = '${role}-' + pm.environment.get('runId') + '@p09.example';
const matches = pm.response.json().messages.filter(m => m.To.some(t => t.Address === address) && (${find}));
const deadlineKey = '${notification ? 'notification' : role}MailDeadline';
if (!matches.length) {
  const deadline = Number(pm.environment.get(deadlineKey)) || Date.now() + 120000;
  pm.environment.set(deadlineKey, deadline);
  pm.test('Mail delivery within predeclared 120-second budget', () => pm.expect(Date.now() < deadline).to.eql(true));
  if (Date.now() < deadline) { setTimeout(() => {}, 2000); pm.execution.setNextRequest(pm.info.requestName); }
} else {
  pm.test('Exactly one matching SMTP message', () => pm.expect(matches.length).to.eql(1));
  pm.environment.set('mailId', matches[0].ID);
}`, { mail: true });
  request('Read ' + (notification ? 'private-safe report notification' : role + ' test OTP'), 'GET', '/api/v1/message/{{mailId}}', 200, undefined,
    notification ? `const text = pm.response.json().Text;
pm.test('Report reference reached merchant; reporter privacy retained', () => { pm.expect(text).to.include(pm.environment.get('reportId').replace(/-/g, '')); pm.expect(text).not.to.include('p09-private-note'); pm.expect(text).not.to.include('customer-' + pm.environment.get('runId') + '@p09.example'); });` :
      `const match = /Code: (\\d{6})/.exec(pm.response.json().Text);
pm.test('Actual delivered OTP available', () => pm.expect(Boolean(match)).to.eql(true));
if (match) pm.environment.set('${role}Otp', match[1]);`, { mail: true });
  if (!notification) request('Confirm ' + role + ' email', 'POST', '/identity/email/verify', 204,
    { accountType: role === 'customer' ? 'Customer' : 'Merchant', email: `${role}-{{runId}}@p09.example`, code: `{{${role}Otp}}` },
    `pm.environment.unset('${role}Otp');`);
}
function captureProduct() { return read('product') + '\n' + version('product'); }
function analytics(name, kind, type, target, script = '') {
  request(name, 'POST', '/analytics/events', 204,
    { eventId: '{{eventId}}', eventType: kind, targetType: type, targetId: `{{${target}Id}}` }, script);
}

request('Anonymous Admin operations denied', 'GET', '/admin/operations', 401);
request('Invalid registration terms denied', 'POST', '/identity/customers/register', 400,
  { username: 'invalid_{{runId}}', email: 'invalid-{{runId}}@p09.example', password: '{{testPassword}}', acceptTerms: false });
for (const role of ['merchant', 'other', 'customer']) register(role);
login('merchant', 'unconfirmed merchant');
request('Unconfirmed merchant setup denied', 'GET', '/merchants/store', 403);
request('Duplicate registration keeps generic contract', 'POST', '/identity/customers/register', 204,
  { username: 'customer_{{runId}}', email: 'customer-{{runId}}@p09.example', password: '{{testPassword}}', acceptTerms: true });
request('Request Customer confirmation before protected features', 'POST', '/identity/email/request', 204,
  { accountType: 'Customer', email: 'customer-{{runId}}@p09.example' });
for (const role of ['merchant', 'other', 'customer']) mail(role);
login('admin');
request('Seeded activities visible', 'GET', '/catalog/activities?language=en&pageSize=30', 200, undefined,
  "pm.test('Explicit approved reference seed present', () => pm.expect(pm.response.json().items.length).to.eql(4)); pm.environment.set('activityId', pm.response.json().items[0].id);");
request('Create compatible category', 'POST', '/admin/catalog/categories', 200,
  { activityId: '{{activityId}}', nameAr: 'اختبار الرحلات', nameEn: 'Journey category {{runId}}', isActive: true }, read('category'));
request('Create owned test governorate', 'POST', '/admin/locations/governorates', 200,
  { nameAr: 'محافظة اختبار {{runId}}', nameEn: 'Journey governorate {{runId}}', isActive: true }, read('governorate'));
request('Create owned test city', 'POST', '/admin/locations/cities', 200,
  { nameAr: 'مدينة اختبار {{runId}}', nameEn: 'Journey city {{runId}}', isActive: true, governorateId: '{{governorateId}}' }, read('city'));
request('Create owned test area', 'POST', '/admin/locations/areas', 200,
  { nameAr: 'منطقة اختبار {{runId}}', nameEn: 'Journey area {{runId}}', isActive: true, governorateId: '{{governorateId}}', cityId: '{{cityId}}' }, read('area'));
login('merchant');
request('Confirmed Pending merchant state', 'GET', '/merchants/review', 200, undefined,
  read('merchantReview') + '\n' + version('merchantReview') + "\npm.test('Pending and confirmed', () => { pm.expect(pm.response.json().status).to.eql('Pending'); pm.expect(pm.response.json().emailConfirmed).to.eql(true); });");
request('Merchant Admin operation denied', 'GET', '/admin/operations', 403);
request('Create Pending store privately', 'POST', '/merchants/store', 200,
  { activityId: '{{activityId}}', details: { name: 'Journey Store {{runId}}', phone: '01012345678', whatsApp: '01012345678' } }, read('store') + '\n' + version('store'));
request('Pending store is not public', 'GET', '/stores/{{storeId}}', 404);
for (const [i, price] of [[1, 125.50], [2, 149.75]]) {
  request('Create Pending branch ' + i, 'POST', '/merchants/stores/{{storeId}}/branches', 200,
    { kind: 'Branch', name: 'Journey branch ' + i, address: 'Synthetic public test address ' + i,
      governorateId: '{{governorateId}}', cityId: '{{cityId}}', areaId: '{{areaId}}',
      latitude: 30.0444 + i * 0.001, longitude: 31.2357 + i * 0.001, publicFixedAddressConfirmed: true,
      phone: '01012345678', hours: Array.from({ length: 7 }, (_, day) => ({ day, closed: true, periods: [] })) }, read('branch' + i));
}
request('Create Pending draft product', 'POST', '/merchants/stores/{{storeId}}/products', 200,
  { name: 'Journeyphone {{runId}}', details: 'Synthetic repeatable journey product', categoryId: '{{categoryId}}' }, captureProduct());
request('Pending publish denied', 'POST', '/merchants/products/{{productId}}/publish', 403,
  { rowVersion: '{{productVersion}}' });
for (const [i, price] of [[1, 125.50], [2, 149.75]]) {
  request('Save branch ' + i + ' price', 'PUT', '/merchants/products/{{productId}}/listings/{{branch' + i + 'Id}}', 200,
    { productRowVersion: '{{productVersion}}', price, availability: 'Available' }, version('product'));
}
request('Upload product image', 'POST', '/merchants/products/{{productId}}/images', 200,
  { RowVersion: '{{productVersion}}', File: '{{fixturePath}}' }, version('product') + "\npm.environment.set('imageId', pm.response.json().images[0].id);", { form: true });
request('Pending product is not public', 'GET', '/products/{{productId}}', 404);
request('Remember pre-edit version', 'GET', '/merchants/products/{{productId}}', 200, undefined,
  "pm.environment.set('staleVersion', pm.response.json().rowVersion);");
request('Edit draft with current version', 'PUT', '/merchants/products/{{productId}}', 200,
  { rowVersion: '{{productVersion}}', name: 'Journeyphone {{runId}}', details: 'Updated synthetic journey details', categoryId: '{{categoryId}}' }, version('product'));
request('Stale product write conflicts', 'PUT', '/merchants/products/{{productId}}', 409,
  { rowVersion: '{{staleVersion}}', name: 'Stale overwrite', details: 'must not replace', categoryId: '{{categoryId}}' });
login('other');
request('Other merchant cannot read product', 'GET', '/merchants/products/{{productId}}', 404);
request('Other merchant cannot read Analytics', 'GET', '/me/analytics/stores/{{storeId}}', 404);
login('admin');
request('Approve prepared merchant', 'POST', '/admin/merchants/{{merchantReviewId}}/approve', 200,
  { rowVersion: '{{merchantReviewVersion}}', reason: 'P09 synthetic journey review' },
  "pm.test('Approved', () => pm.expect(pm.response.json().status).to.eql('Approved'));");
login('merchant', 'approved merchant');
request('Refresh draft version after approval', 'GET', '/merchants/products/{{productId}}', 200, undefined, version('product'));
request('Publish eligible product', 'POST', '/merchants/products/{{productId}}/publish', 200,
  { rowVersion: '{{productVersion}}' }, version('product') + "\npm.test('Published', () => pm.expect(pm.response.json().status).to.eql('Published'));");
request('Public product has both branch prices', 'GET', '/products/{{productId}}', 200, undefined,
  "pm.test('Two distinct approved prices', () => { const prices = pm.response.json().listings.map(x => x.price).sort((a,b)=>a-b); pm.expect(prices).to.eql([125.50,149.75]); });");
request('Public product image bytes', 'GET', '/products/{{productId}}/images/{{imageId}}/display', 200, undefined,
  "pm.test('PNG public derivative', () => pm.expect(pm.response.headers.get('Content-Type')).to.include('image/png'));");
request('Search by area after real worker projection', 'GET', '/search/products?areaId={{areaId}}&text=Journeyphone&pageSize=20', 200, undefined, `
const matches = pm.response.json().items.filter(x => x.productId === pm.environment.get('productId'));
if (matches.length !== 2) {
  const deadline = Number(pm.environment.get('projectionDeadline')) || Date.now() + 120000;
  pm.environment.set('projectionDeadline', deadline);
  pm.test('Real worker projection and FTS within 120 seconds', () => pm.expect(Date.now() < deadline).to.eql(true));
  if (Date.now() < deadline) { setTimeout(() => {}, 2000); pm.execution.setNextRequest(pm.info.requestName); }
} else pm.test('Area search retains both branch identities and prices', () => { pm.expect(matches.map(x => x.price).sort((a,b)=>a-b)).to.eql([125.50,149.75]); pm.expect(new Set(matches.map(x => x.branchId)).size).to.eql(2); });`);
request('Precise location search distances', 'GET', '/search?latitude=30.0444&longitude=31.2357&text=Journeyphone&kind=Products&sort=Nearest', 200, undefined,
  "pm.test('Precise scope and distances', () => { const p = pm.response.json(); pm.expect(p.scope.mode).to.eql('Precise'); pm.expect(p.products.items.filter(x => x.productId === pm.environment.get('productId')).length).to.eql(2); p.products.items.forEach(x => pm.expect(x.distanceMeters).to.be.at.least(0)); });");
request('Invalid mixed search scope rejected', 'GET', '/search?areaId={{areaId}}&latitude=30&longitude=31', 400);
request('GET alone does not create views', 'GET', '/me/analytics/stores/{{storeId}}', 200, undefined,
  "pm.test('No implicit GET metrics', () => pm.expect(pm.response.json().counts.productViews).to.eql(0));");
request('Logout before visitor journey', 'POST', '/identity/logout', 204);
request('Visitor receipt from real HTTPS', 'GET', '/analytics/visitor', 204, undefined,
  "pm.environment.set('eventId', pm.variables.replaceIn('{{$guid}}')); pm.test('Protected no-store visitor receipt', () => { pm.expect(pm.response.headers.get('Cache-Control')).to.include('no-store'); pm.expect(pm.response.headers.all().some(x => x.key.toLowerCase() === 'set-cookie' && x.value.includes('__Host-HawalekNow.Analytics=') && /httponly/i.test(x.value) && /secure/i.test(x.value))).to.eql(true); });");
analytics('Visitor product view', 'ProductView', 'Product', 'product');
analytics('Visitor same event retry', 'ProductView', 'Product', 'product');
login('customer');
request('Confirmed customer session', 'GET', '/identity/me', 200, undefined,
  "pm.test('Confirmed customer only', () => { pm.expect(pm.response.json().accountType).to.eql('Customer'); pm.expect(pm.response.json().emailConfirmed).to.eql(true); });");
request('Missing CSRF logout denied', 'POST', '/identity/logout', 400);
request('Rejected CSRF did not revoke session', 'GET', '/identity/me', 200);
analytics('Same event identifier after login has separate history', 'ProductView', 'Product', 'product');
analytics('Registered same event retry', 'ProductView', 'Product', 'product');
request('Invalid client save event rejected', 'POST', '/analytics/events', 400,
  { eventId: '{{eventId}}', eventType: 'ProductSave', targetType: 'Product', targetId: '{{productId}}' });
request('Customer Admin operations denied', 'GET', '/admin/operations', 403);
request('Customer merchant setup denied', 'GET', '/merchants/store', 403);
request('Save product favorite', 'PUT', '/me/favorites/products/{{productId}}', 204);
request('Repeat product favorite is idempotent', 'PUT', '/me/favorites/products/{{productId}}', 204);
request('Save store favorite', 'PUT', '/me/favorites/stores/{{storeId}}', 204);
request('Customer product favorite list', 'GET', '/me/favorites/products', 200, undefined,
  "pm.test('One favorite despite retry', () => pm.expect(pm.response.json().items.length).to.eql(1));");
request('Create product report with private attachment', 'POST', '/reports/products/{{productId}}', 200,
  { Reason: 'WrongPrice', Note: 'p09-private-note', File: '{{fixturePath}}' }, read('report') + "\npm.test('Private attachment accepted', () => pm.expect(pm.response.json().hasAttachment).to.eql(true));", { form: true });
request('Repeated report creates an independent receipt', 'POST', '/reports/products/{{productId}}', 200,
  { Reason: 'WrongPrice', Note: 'repeat submission' },
  "pm.test('Existing report multiplicity contract retained', () => { const r = pm.response.json(); pm.expect(r.id).not.to.eql(pm.environment.get('reportId')); pm.expect(r.targetId).to.eql(pm.environment.get('productId')); pm.expect(r.status).to.eql('Open'); pm.expect(r.hasAttachment).to.eql(false); });", { form: true });
request('Customer cannot fetch Admin attachment', 'GET', '/admin/reports/{{reportId}}/attachment', 403);
request('Guessed public attachment route is absent', 'GET', '/reports/{{reportId}}/attachment', 404);
login('admin');
request('Admin reads private report metadata', 'GET', '/admin/reports/{{reportId}}', 200, undefined,
  version('report') + "\npm.test('Review sees private note only here', () => pm.expect(pm.response.json().note).to.eql('p09-private-note'));");
request('Admin downloads private PNG', 'GET', '/admin/reports/{{reportId}}/attachment', 200, undefined,
  "pm.test('PNG and no-store', () => { pm.expect(pm.response.headers.get('Content-Type')).to.include('image/png'); pm.expect(pm.response.headers.get('Cache-Control')).to.include('no-store'); });");
request('Move report UnderReview', 'PUT', '/admin/reports/{{reportId}}/review', 200,
  { status: 'UnderReview', rowVersion: '{{reportVersion}}', reason: 'P09 synthetic evidence checked' },
  "pm.environment.set('oldReportVersion', pm.environment.get('reportVersion'));\n" + version('report'));
request('Stale report review conflicts', 'PUT', '/admin/reports/{{reportId}}/review', 409,
  { status: 'Resolved', rowVersion: '{{oldReportVersion}}', reason: 'stale decision must not apply' });
request('Resolve reviewed report and enqueue merchant notice', 'PUT', '/admin/reports/{{reportId}}/review', 200,
  { status: 'Resolved', rowVersion: '{{reportVersion}}', reason: 'P09 review confirms synthetic mismatch' }, version('report'));
request('Repeat final decision conflicts', 'PUT', '/admin/reports/{{reportId}}/review', 409,
  { status: 'Resolved', rowVersion: '{{reportVersion}}', reason: 'no duplicate notice' });
request('Admin aggregate operations only', 'GET', '/admin/operations', 200, undefined,
  "pm.test('Aggregate health without payloads', () => { const p = pm.response.json(); pm.expect(p).to.have.property('jobs'); pm.expect(JSON.stringify(p)).not.to.include('protectedPayload'); pm.expect(JSON.stringify(p)).not.to.include('p09-private-note'); });");
mail('merchant', true);
login('merchant', 'merchant checks final counts');
request('Merchant aggregate counts prove history separation and favorite idempotency', 'GET', '/me/analytics/stores/{{storeId}}', 200, undefined,
  "pm.test('Two separate views and one actual save per target', () => { const p = pm.response.json(); pm.expect(p.counts.productViews).to.eql(2); pm.expect(p.counts.productSaves).to.eql(1); pm.expect(p.counts.storeSaves).to.eql(1); pm.expect(p.currentProductFavorites).to.eql(1); pm.expect(p.currentStoreFavorites).to.eql(1); pm.expect(p).not.to.have.property('events'); pm.expect(p).not.to.have.property('visitorId'); });");
request('Merchant product count page', 'GET', '/me/analytics/stores/{{storeId}}/products', 200, undefined,
  "pm.test('Scoped product counters only', () => { const p = pm.response.json(); pm.expect(p.items.length).to.eql(1); pm.expect(p.items[0].counts.productViews).to.eql(2); pm.expect(p.items[0].currentFavorites).to.eql(1); });");
request('Merchant private report denied', 'GET', '/admin/reports/{{reportId}}', 403);

const prerequest = String.raw`
const base = pm.environment.get('baseUrl');
const mail = pm.environment.get('mailpitUrl');
if (!/^https:\/\/(localhost|127\.0\.0\.1):\d+$/.test(base || '')) throw new Error('Use only owned loopback HTTPS with certificate validation.');
if (!/^http:\/\/127\.0\.0\.1:\d+$/.test(mail || '')) throw new Error('Use only isolated loopback Mailpit.');
if (!['GET','HEAD','OPTIONS'].includes(pm.request.method.toUpperCase()) && !pm.info.requestName.startsWith('Missing CSRF')) {
  pm.sendRequest({ url: base + '/api/v1/identity/csrf', method: 'GET' }, (error, response) => {
    if (error || response.code !== 200) throw new Error('CSRF bootstrap failed.');
    const token = response.json();
    pm.request.headers.upsert({ key: token.headerName, value: token.requestToken });
  });
}`;
const collection = { info: { name: 'HawalekNow P09 repeatable real journeys',
  schema: 'https://schema.getpostman.com/json/collection/v2.1.0/collection.json',
  description: 'Run only against newly owned test SQL/FTS, standalone HTTPS API and local Mailpit. The protected bootstrap creates a new database, seeds references/Admin explicitly, and generates credentials, image and TLS trust. Full collection is sequential. Runtime environment/cookies/mail must never be exported or committed. Real workers retain their minute schedule; mail and projection polls have a declared 120-second budget. Personal user trial and teaching remain Deferred. No production test-clock/backdoor.' },
  event: [event('prerequest', prerequest)], item: items };
const target = path.join(__dirname, '../postman/HawalekNow.P09.postman_collection.json');
if (new Set(items.map(i => i.name)).size !== items.length) throw new Error('Every sequential request needs a distinct evidence name.');
for (const value of [...collection.event, ...items.flatMap(i => i.event || [])]) new Function(value.script.exec.join('\n'));
const serialized = JSON.stringify(collection, null, 2) + '\n';
if (process.argv.includes('--check')) {
  if (fs.readFileSync(target, 'utf8') !== serialized) throw new Error('Regenerate the importable collection.');
} else fs.writeFileSync(target, serialized);
const template = { name: 'HawalekNow P09 isolated test template', _postman_variable_scope: 'environment',
  values: ['baseUrl','mailpitUrl','adminEmail','adminPassword','testPassword','runId','fixturePath'].map(key =>
    ({ key, value: '', type: /Password/.test(key) ? 'secret' : 'default', enabled: true })) };
const envTarget = path.join(__dirname, '../postman/HawalekNow.P09.Local.postman_environment.json');
const envSerialized = JSON.stringify(template, null, 2) + '\n';
if (process.argv.includes('--check')) {
  if (fs.readFileSync(envTarget, 'utf8') !== envSerialized) throw new Error('Template environment mismatch.');
} else fs.writeFileSync(envTarget, envSerialized);
console.log(`P09 collection artifact: ${items.length} sequential requests; environment values blank. Actual runtime proof is separate.`);
