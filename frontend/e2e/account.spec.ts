import { Mailbox } from './mailbox';
import { setTimeout as delay } from 'node:timers/promises';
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
  test.setTimeout(800000);
  const username = 'p11' + randomUUID().replaceAll('-', '');
  const email = username + '@example.test';
  const inbox = new Mailbox(email);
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
    await expect(page.locator('#resend')).toBeDisabled();
    const first = await inbox.next();
    await page.fill('#code', first === '000000' ? '000001' : '000000');
    await submit(page, 'email/verify', 400);
    await expect(page.getByRole('alert')).toBeVisible();
    let code = first;
    if (!compact) {
      await expect(page.locator('#resend')).toBeEnabled({ timeout: 70000 });
      const resend = page.waitForResponse((r) => r.url().endsWith('/identity/email/request'));
      await page.locator('#resend').click();
      expect((await resend).status()).toBe(204);
      await expect(page.locator('#resend')).toBeDisabled();
      code = await inbox.next();
      expect(code !== first).toBe(true);
      await page.fill('#code', first);
      await submit(page, 'email/verify', 400);
    }
    await page.fill('#code', code);
    await submit(page, 'email/verify');
    await expect(page.locator('.success')).toBeVisible();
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

test('@p11 expired confirmation is rejected by the real API after ten minutes', async ({
  page,
}) => {
  test.setTimeout(840000);
  const name = 'p11' + randomUUID().replaceAll('-', '');
  const email = name + '@example.test';
  const inbox = new Mailbox(email);
  await page.goto('/en/auth/register/customer');
  await page.fill('#username', name);
  await page.fill('#email', email);
  await page.fill('#password', randomBytes(20).toString('hex'));
  await page.check('#terms');
  await submit(page, 'customers/register');
  const expiresAfter = Date.now() + 602000;
  const code = await inbox.next();
  await delay(Math.max(0, expiresAfter - Date.now()));
  await page.fill('#code', code);
  await submit(page, 'email/verify', 400);
  await expect(page.getByRole('alert')).toContainText('expired');
});
