import { test, expect } from '@playwright/test';
test('@p10 HTTPS proxy preserves CSRF cookie flags and public reads', async ({ page, context }) => {
  await page.goto('/ar');
  const evidence = await page.evaluate(async () => {
    const csrf = await fetch('/api/v1/identity/csrf', { credentials: 'same-origin' });
    const body = await csrf.json();
    const read = await fetch('/api/v1/catalog/activities?language=en', {
      headers: { 'X-Correlation-ID': 'p10-public-read' },
    });
    return {
      status: csrf.status,
      header: body.headerName,
      issued: !!body.requestToken,
      cache: csrf.headers.get('cache-control'),
      visible: document.cookie.includes('HawalekNow.Csrf'),
      persisted: JSON.stringify(localStorage).includes(body.requestToken),
      read: read.status,
      correlation: read.headers.get('x-correlation-id'),
      items: (await read.json()).items.length,
    };
  });
  expect(evidence).toEqual({
    status: 200,
    header: 'X-CSRF-TOKEN',
    issued: true,
    cache: 'no-store',
    visible: false,
    persisted: false,
    read: 200,
    correlation: 'p10-public-read',
    items: 4,
  });
  const cookie = (await context.cookies()).find((c) => c.name === '__Host-HawalekNow.Csrf');
  expect([cookie?.secure, cookie?.httpOnly, cookie?.sameSite, cookie?.path]).toEqual([
    true,
    true,
    'Strict',
    '/',
  ]);
  const html = await (await page.reload())!.text();
  expect(html.includes(cookie!.value)).toBe(false);
});
