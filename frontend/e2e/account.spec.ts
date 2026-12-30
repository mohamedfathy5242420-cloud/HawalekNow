import { readFileSync } from 'node:fs';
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
async function requestConfirmation(page: Page, email: string) {
  await page.fill('#email', email);
  const response = page.waitForResponse((r) => r.url().endsWith('/identity/email/request'));
  await page.click('#resend');
  expect((await response).status()).toBe(204);
}
async function login(
  page: Page,
  type: 'Customer' | 'Merchant' | 'Admin',
  identifier: string,
  password: string,
  language = 'en',
) {
  await page.goto('/' + language + (type === 'Admin' ? '/admin/login' : '/auth/login'));
  if (type !== 'Admin') await page.selectOption('#accountType', type);
  await page.fill('#identifier', identifier);
  await page.fill('#password', password);
  await submit(page, 'login');
  await expect(page.locator('#role')).toBeVisible();
}
test('@p11 separate accounts with the same email, actual HTTPS and SQL', async ({
  page,
  browser,
}) => {
  test.setTimeout(800000);
  const username = 'p11' + randomUUID().replaceAll('-', '');
  const email = username + '@example.test';
  const inbox = new Mailbox(email);
  const password = randomBytes(4).toString('hex');
  await page.goto('/en/account');
  await expect(page).toHaveURL(/auth\/login/);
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
      const policy = await page.evaluate(
        async (url) => {
          const response = await fetch(url);
          return { status: response.status, html: await response.text() };
        },
        '/' + language + '/' + path,
      );
      expect(policy.status).toBe(200);
      expect(policy.html).toContain(compact ? 'Local testing only' : 'للتجربة المحلية فقط');
    }
    await page.fill('#username', username);
    await page.fill('#email', email);
    await page.fill('#password', password);
    await page.locator('button[type="submit"]').click();
    await expect(page.getByRole('alert')).toBeVisible();
    await page.check('#terms');
    await page.fill('#password', password.slice(0, 7));
    await page.locator('button[type="submit"]').click();
    await expect(page.locator('#password-help.field-error')).toContainText(
      compact ? '8–128' : '8 إلى 128',
    );
    await page.fill('#password', password);
    await submit(page, role + 's/register');
    if (role === 'customer') {
      await expect(page).toHaveURL(/\/ar\/auth\/login\?registration=received$/);
      await expect(page.getByRole('status')).toContainText('تم استلام طلب التسجيل');
      await expect(page.locator('#code')).toHaveCount(0);
      await page.fill('#identifier', email);
      await page.fill('#password', password);
      await submit(page, 'login');
      await expect(page.locator('dd bdi[dir=ltr]')).toHaveText(email);
      await expect(page.locator('a[href$="/auth/confirm-email"]')).toHaveCount(0);
      expect(
        await page.evaluate(
          async () => (await (await fetch('/api/v1/identity/me')).json()).emailConfirmed,
        ),
      ).toBe(false);
      continue;
    }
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
    await expect(page.locator('#resend')).toBeEnabled({ timeout: 70000 });
    await requestConfirmation(page, email);
    await expect(page.locator('#resend')).toBeDisabled();
    const code = await inbox.next();
    expect(code !== first).toBe(true);
    await page.fill('#code', first);
    await submit(page, 'email/verify', 400);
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
  await login(page, 'Customer', email, password, 'ar');
  await expect(page.locator('dd bdi[dir=ltr]')).toHaveText(email);
  const cookies = (await page.context().cookies()).filter((c) =>
    /^__Host-HawalekNow\.(Access|Refresh|Csrf)$/.test(c.name),
  );
  expect(cookies.length).toBe(3);
  expect(
    cookies.every((c) => c.secure && c.httpOnly && c.sameSite === 'Strict' && c.path === '/'),
  ).toBe(true);
  expect(await page.evaluate(() => document.cookie.includes('HawalekNow.'))).toBe(false);
  expect(
    await page.evaluate(async () => (await fetch('/api/v1/identity/admin/session')).status),
  ).toBe(403);
  await page.goto('/ar/admin/account');
  await expect(page).toHaveURL(/\/ar\/account$/);
  const customerSession = await page.evaluate(
    async () => (await (await fetch('/api/v1/identity/me')).json()).sessionId as string,
  );
  await login(page, 'Merchant', username, password);
  await expect(page.locator('#merchant-status')).toHaveText('Pending');
  const ownership = await page.evaluate(async (id) => {
    const base = '/api/v1/identity/';
    const sessions: { id: string }[] = await (await fetch(base + 'sessions')).json();
    const csrf = await (await fetch(base + 'csrf')).json();
    const denied = await fetch(base + 'sessions/' + id, {
      method: 'DELETE',
      headers: { 'X-CSRF-TOKEN': csrf.requestToken },
    });
    return {
      hidden: sessions.length === 1 && sessions.every((s) => s.id !== id),
      status: denied.status,
      apiRejected: !!denied.headers.get('x-correlation-id'),
    };
  }, customerSession);
  expect(ownership).toEqual({ hidden: true, status: 404, apiRejected: true });
  const secondTab = await page.context().newPage();
  let rotations = 0;
  page.context().on('request', (r) => {
    if (r.url().endsWith('/identity/refresh')) rotations++;
  });
  await page.context().clearCookies({ name: '__Host-HawalekNow.Access' });
  await Promise.all([page.reload(), secondTab.goto('/en/account')]);
  await expect(page.locator('#merchant-status')).toBeVisible();
  await expect(secondTab.locator('#merchant-status')).toBeVisible();
  expect(rotations).toBe(1);
  await secondTab.close();

  const extra = await browser.newPage({ baseURL: 'https://127.0.0.1:4443' });
  await extra.goto('/en/account/sessions');
  await expect(extra).toHaveURL(/auth\/login\?returnTo=/);
  await extra.selectOption('#accountType', 'Merchant');
  await extra.fill('#identifier', email);
  await extra.fill('#password', password);
  await submit(extra, 'login');
  await expect(extra.locator('article.session')).toHaveCount(2);
  await page.click('#sessions');
  await expect(page.locator('article.session')).toHaveCount(2);
  await page.click('.revoke');
  await page.click('#confirm-revoke');
  await expect(page.locator('article.session')).toHaveCount(1);
  const rejected = extra.waitForResponse((r) => r.url().endsWith('/identity/refresh'));
  await extra.reload();
  expect((await rejected).status()).toBe(401);
  await expect(extra).toHaveURL(/auth\/login/);
  await extra.close();
  await page.goto('/en/account');
  await page.click('#logout-all');
  await page.click('#confirm-all');
  await expect(page).toHaveURL(/auth\/login/);
  expect(await page.evaluate(async () => (await fetch('/api/v1/identity/me')).status)).toBe(401);
  const admin = JSON.parse(readFileSync(resolve('../tmp/p10/private/p11-admin.json'), 'utf8'));
  await login(page, 'Admin', admin.email, admin.password);
  await expect(page.locator('#admin')).toBeVisible();
  expect(await page.evaluate(async () => (await fetch('/api/v1/merchants/account')).status)).toBe(
    403,
  );
  await expect(page.locator('app-delete-account')).toHaveCount(0);
  await page.click('#logout');
  await expect(page).toHaveURL(/admin\/login/);
  expect(
    (await page.context().cookies()).some(
      (c) => c.name.endsWith('.Access') || c.name.endsWith('.Refresh'),
    ),
  ).toBe(false);

  const other = await browser.newPage({ baseURL: 'https://127.0.0.1:4443' });
  await login(other, 'Customer', email, password);
  const changed = randomBytes(4).toString('hex');
  await page.goto('/ar/auth/forgot-password');
  await page.fill('#email', email);
  await submit(page, 'password/request');
  const reset = await inbox.next('PasswordReset');
  await page.fill('#code', reset === '000000' ? '000001' : '000000');
  await page.fill('#newPassword', changed.slice(0, 7));
  await page.locator('button[type="submit"]').click();
  await expect(page.locator('#newPassword-help.field-error')).toContainText('8 إلى 128');
  await page.fill('#newPassword', changed);
  await submit(page, 'password/reset', 400);
  await expect(page.getByRole('alert')).toBeVisible();
  await page.fill('#code', reset);
  await submit(page, 'password/reset');
  await expect(page.locator('.success')).toBeVisible();
  const me = () => other.evaluate(async () => (await fetch('/api/v1/identity/me')).status);
  expect(await me()).toBe(401);
  await page.goto('/en/auth/login');
  await page.fill('#identifier', email);
  await page.fill('#password', password);
  await submit(page, 'login', 401);
  await login(page, 'Customer', email, changed);
  await login(other, 'Customer', email, changed);
  await page.click('summary');
  await page.fill('#password', changed);
  await page.click('#delete-account');
  await expect(page.locator('.field-error')).toBeVisible();
  expect(await me()).toBe(200);
  await page.check('#acknowledge');
  await submit(page, 'account');
  expect(await me()).toBe(401);
  await expect(page.locator('#recover')).toBeVisible();
  await page.locator('header a.entry').first().click();
  await expect(page).toHaveURL(/auth\/login$/);
  await page.click('a[href$="/auth/recover-account"]');
  await page.fill('#email', email);
  await submit(page, 'recovery/request');
  const recovery = await inbox.next('AccountRecovery');
  await page.fill('#code', recovery === '000000' ? '000001' : '000000');
  await submit(page, 'recovery/verify', 400);
  await page.fill('#code', recovery);
  await submit(page, 'recovery/verify');
  await expect(page.locator('.success')).toBeVisible();
  expect(await me()).toBe(401);
  await other.close();
  expect(await page.evaluate(async () => (await fetch('/api/v1/identity/me')).status)).toBe(401);
  await login(page, 'Customer', email, changed);
  await expect(page.locator('dd bdi[dir=ltr]')).toHaveText(email);
  execFileSync(
    process.env['P10_PWSH'] || 'pwsh',
    ['-NoProfile', '-File', resolve('tools/suspend-test-customer.ps1'), email],
    { windowsHide: true, stdio: 'ignore' },
  );
  expect(await page.evaluate(async () => (await fetch('/api/v1/identity/me')).status)).toBe(401);
  await page.reload();
  await expect(page).toHaveURL(/auth\/login/);
  await page.fill('#identifier', email);
  await page.fill('#password', changed);
  await submit(page, 'login', 401);
});

test('@p11 expired confirmation is rejected by the real API after ten minutes', async ({
  page,
}) => {
  test.setTimeout(840000);
  const name = 'p11' + randomUUID().replaceAll('-', '');
  const email = name + '@example.test';
  const inbox = new Mailbox(email);
  await page.goto('/en/auth/register/merchant');
  await page.fill('#username', name);
  await page.fill('#email', email);
  const password = randomBytes(20).toString('hex');
  await page.fill('#password', password);
  await page.check('#terms');
  await submit(page, 'merchants/register');
  await expect(page).toHaveURL(/auth\/confirm-email$/);
  const signed = await page.context().newPage();
  await login(signed, 'Merchant', email, password);
  await expect(signed.locator('#unconfirmed')).toBeVisible();
  const expiresAfter = Date.now() + 602000;
  const code = await inbox.next();
  await delay(Math.max(0, expiresAfter - Date.now()));
  const rotated = signed.waitForResponse((r) => r.url().endsWith('/identity/refresh'));
  await signed.reload();
  expect((await rotated).status()).toBe(204);
  await expect(signed.locator('#unconfirmed')).toBeVisible();
  await signed.close();
  await page.fill('#code', code);
  await submit(page, 'email/verify', 400);
  await expect(page.getByRole('alert')).toContainText('expired');
});

test('@p11 respects the API resend quota and Retry-After across reloads', async ({ page }) => {
  // A nonexistent mailbox consumes only the per-peer HTTP quota. No user receives email.
  const email = 'p11' + randomUUID().replaceAll('-', '') + '@example.test';
  // Allow a fixed window that started in the preceding journey to roll over once.
  for (let attempt = 0; attempt < 11; attempt++) {
    await page.goto('/en/auth/confirm-email');
    await page.fill('#email', email);
    const response = page.waitForResponse((r) => r.url().endsWith('/identity/email/request'));
    await page.click('#resend');
    const result = await response;
    if (result.status() === 429) {
      expect(Number(result.headers()['retry-after'])).toBeGreaterThan(0);
      await expect(page.getByRole('alert')).toContainText(/Too many requests.*\d+ seconds/);
      await expect(page.locator('#resend')).toBeDisabled();
      await expect(page.locator('button[type=submit]')).toBeDisabled();
      return;
    }
    expect(result.status()).toBe(204);
    await expect(page.locator('#resend')).toBeDisabled();
  }
  throw Error('Expected the send-code quota to reject further requests');
});
