import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { PLATFORM_ID } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { afterEach, it, expect } from 'vitest';
import { apiInterceptor, browserOrigin } from './api-interceptor';
import { apiOrigin, csrfPath, siteOrigin } from './api-paths';
import { ReferenceApi } from './reference-api';

const target = '/api/v1/catalog/activities';
function setup(platform = 'browser', origin = siteOrigin) {
  TestBed.configureTestingModule({
    providers: [
      { provide: PLATFORM_ID, useValue: platform },
      { provide: browserOrigin, useValue: origin },
      provideHttpClient(withInterceptors([apiInterceptor])),
      provideHttpClientTesting(),
    ],
  });
  return { http: TestBed.inject(HttpClient), backend: TestBed.inject(HttpTestingController) };
}
afterEach(() => TestBed.inject(HttpTestingController).verify());

it.each(['POST', 'PUT', 'PATCH', 'DELETE'])(
  'binds a fresh token to each %s, never retrying writes',
  async (method) => {
    const { http, backend } = setup();
    for (let i = 0; i < 2; i++) {
      const pending = firstValueFrom(http.request(method, target));
      const csrf = backend.expectOne({ url: csrfPath, method: 'GET' });
      expect(csrf.request.withCredentials).toBe(true);
      expect(csrf.request.transferCache).toBe(false);
      const marker = crypto.randomUUID();
      csrf.flush({ headerName: 'X-CSRF-TOKEN', requestToken: marker });
      const write = backend.expectOne({ url: target, method });
      expect(write.request.headers.get('X-CSRF-TOKEN')).toEqual(marker);
      expect(write.request.headers.has('Authorization')).toBe(false);
      expect(write.request.body).toBeNull();
      expect(write.request.redirect).toBe('error');
      write.flush({}, { status: 409, statusText: 'Conflict' });
      await expect(pending).rejects.toMatchObject({ message: 'conflict' });
    }
  },
);
it('fails closed for foreign destinations, unsafe header names and caller credentials', async () => {
  const { http, backend } = setup();
  for (const url of [
    'https://example.org/api/v1/example',
    '//example.org/',
    '/api/v1/../elsewhere',
    '/api/v1/%2fexample',
    '/api/v1/a\\b',
  ]) {
    await expect(firstValueFrom(http.post(url, {}))).rejects.toBeDefined();
  }
  await expect(
    firstValueFrom(http.get(target, { headers: { Authorization: 'invalid' } })),
  ).rejects.toBeDefined();
  const result = firstValueFrom(http.post(target, {}));
  backend
    .expectOne(csrfPath)
    .flush({ headerName: 'Authorization', requestToken: crypto.randomUUID() });
  await expect(result).rejects.toBeDefined();
});
it('rejects an untrusted page even for same-origin requests', async () => {
  const { http } = setup('browser', 'http://127.0.0.1:4443');
  await expect(firstValueFrom(http.get(target))).rejects.toBeDefined();
});
it('restricts SSR to public reads with no ambient credentials or custom headers', async () => {
  const { http, backend } = setup('server');
  await expect(firstValueFrom(http.get(csrfPath))).rejects.toBeDefined();
  await expect(firstValueFrom(http.get('/api/v1/identity/me'))).rejects.toBeDefined();
  await expect(firstValueFrom(http.delete(target))).rejects.toBeDefined();
  const result = firstValueFrom(http.get(target, { headers: { 'X-Private': 'test' } }));
  const read = backend.expectOne(apiOrigin + target);
  expect(read.request.withCredentials).toBe(false);
  expect(read.request.credentials).toBe('omit');
  expect(read.request.headers.keys()).toEqual(['X-Correlation-ID']);
  read.flush([]);
  await result;
});
it.each([
  [401, 'unauthorized'],
  [403, 'forbidden'],
  [429, 'limited'],
  [500, 'unavailable'],
] as const)('maps %i without exposing diagnostic values', async (status, message) => {
  const { http, backend } = setup();
  const start = Date.now();
  const result = firstValueFrom(http.get(target)).catch((e) => e);
  const read = backend.expectOne(target);
  expect(read.request.headers.has('X-CSRF-TOKEN')).toBe(false);
  read.flush(
    { detail: 'private', correlationId: 'bad id' },
    { status, statusText: 'invalid', headers: { 'Retry-After': '5' } },
  );
  const error = await result;
  expect(error.retryAt).toBeGreaterThanOrEqual(start + 5000);
  expect(error.message).toBe(message);
  expect(error.correlationId).toBeUndefined();
  expect(JSON.stringify(error)).not.toContain('private');
});
it('keeps both parent IDs across pages and projects public columns', async () => {
  const { backend } = setup();
  const data = firstValueFrom(TestBed.inject(ReferenceApi).areas('en', 'parent', 'child'));
  for (const page of [1, 2]) {
    const read = backend.expectOne(
      (req) => req.url.endsWith('/areas') && req.params.get('page') === String(page),
    );
    expect(read.request.params.get('governorateId')).toEqual('parent');
    expect(read.request.params.get('cityId')).toEqual('child');
    read.flush({
      items: [{ id: String(page), name: 'Area ' + page, other: 'not public' }],
      page,
      hasMore: page === 1,
    });
  }
  expect(await data).toEqual([
    { id: '1', name: 'Area 1' },
    { id: '2', name: 'Area 2' },
  ]);
});
