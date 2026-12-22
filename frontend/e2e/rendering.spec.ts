import { expect, test } from '@playwright/test';

test('@p10 public HTML hydrates in place, independent of session and query', async ({
  page,
  context,
  baseURL,
}) => {
  const errors: string[] = [];
  page.on('pageerror', (e) => errors.push(e.name));
  page.on('console', (entry) => {
    if (/NG05\d+/.test(entry.text())) errors.push('hydration');
  });
  await context.addCookies([{ url: baseURL!, name: 'canary', value: 'NO_SERVER_ECHO' }]);
  await page.addInitScript(() => {
    const observer = new MutationObserver(() => {
      const heading = document.querySelector('h1');
      if (heading) {
        Object.assign(window, { originalHeading: heading });
        observer.disconnect();
      }
    });
    observer.observe(document, { childList: true, subtree: true });
  });
  for (const path of ['/', '/en', '/ar', '/ar/404', '/en/missing', '/unexpected']) {
    const r = await page.goto(path + '?private=NO_SERVER_ECHO');
    const found = ['/', '/en', '/ar'].includes(path);
    expect(r?.status()).toBe(found ? 200 : 404);
    const html = await r!.text();
    expect(html.includes('<h1') && html.includes('ngh=')).toBe(true);
    expect(
      /NO_SERVER_ECHO|__Host-|requestToken|csrf|accessToken|refreshToken|sessionId/i.test(html),
    ).toBe(false);
    await expect(page.locator('html')).toHaveAttribute('data-interactive', 'true');
    expect(
      await page.evaluate(
        () => Reflect.get(window, 'originalHeading') === document.querySelector('h1'),
      ),
    ).toBe(true);
  }
  expect(errors).toEqual([]);
});
