import { test, expect, Page } from '@playwright/test';
import { execFileSync } from 'node:child_process';
import { resolve } from 'node:path';
import { randomBytes, randomUUID } from 'node:crypto';

async function submit(page: Page, endpoint: string, status = 204) {
  const result = page.waitForResponse((r) => r.url().endsWith('/api/v1/identity/' + endpoint));
  await page.locator('button[type="submit"]').click();
  expect((await result).status()).toBe(status);
}
test('@p11 separate accounts with the same email, actual HTTPS and SQL', async ({ page }) => {
  test.setTimeout(200000);
  const username = 'p11' + randomUUID().replaceAll('-', '');
  const email = username + '@example.test';
  const password = randomBytes(20).toString('hex');
  for (const role of ['customer', 'merchant']) {
    const compact = role === 'merchant';
    await page.setViewportSize(
      compact ? { width: 375, height: 812 } : { width: 1366, height: 860 },
    );
    const language = compact ? 'en' : 'ar';
    const response = await page.goto('/' + language + '/auth/register/' + role);
    expect(response?.status()).toBe(200);
    expect(response?.headers()['x-robots-tag']).toBe('noindex');
    await expect(page.locator('#username')).toBeVisible();
    for (const path of ['terms', 'privacy']) {
      const policy = await page.request.get('/' + language + '/' + path);
      expect(policy.status()).toBe(200);
      expect(await policy.text()).toContain(compact ? 'Local testing only' : 'للتجربة المحلية فقط');
    }
    await page.fill('#username', username);
    await page.fill('#email', email);
    await page.fill('#password', password);
    await page.locator('button[type="submit"]').click();
    await expect(page.getByRole('alert')).toBeVisible();
    await page.check('#terms');
    await submit(page, role + 's/register');
    await expect(page).toHaveURL(/confirm-email$/);
    expect(page.url().includes(username)).toBe(false);
    await expect(page.getByText(compact ? /If eligible/ : /لو كانت البيانات/)).toBeVisible();
    expect(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth)).toBe(
      true,
    );
  }
  execFileSync(
    process.env['P10_PWSH'] || 'pwsh',
    ['-NoProfile', '-File', resolve('tools/check-registration.ps1'), email],
    { windowsHide: true, stdio: 'ignore' },
  );
  const denied = await page.evaluate(async () =>
    Promise.all(
      ['customers', 'admins'].map(
        async (role) =>
          (await fetch('/api/v1/identity/' + role + '/register', { method: 'POST' })).status,
      ),
    ),
  );
  expect(denied).toEqual([403, 404]);
});
