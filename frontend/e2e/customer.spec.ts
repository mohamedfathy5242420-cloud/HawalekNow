import { randomBytes, randomUUID } from 'node:crypto';
import { expect, test } from '@playwright/test';

test('@p11 Customer can register, then sign in again with an unconfirmed email', async ({
  page,
}) => {
  const language = test.info().project.name === 'mobile' ? 'en' : 'ar';
  const username = 'p11' + randomUUID().replaceAll('-', '');
  const email = username + '@example.test';
  const password = randomBytes(20).toString('hex');
  const confirmation = page.locator('a[href$="/auth/confirm-email"]');
  const formButton = page.locator('button[type=submit]');
  const confirmationCalls: string[] = [];
  page.on('request', (request) => {
    if (/\/identity\/email\/(request|verify)$/.test(request.url())) {
      confirmationCalls.push(request.method());
    }
  });
  await page.goto('/' + language + '/auth/register/customer');
  await page.fill('#username', username);
  await page.fill('#email', email);
  await page.fill('#password', password);
  await formButton.click();
  await expect(page.getByRole('alert')).toBeVisible();
  await page.check('#terms');
  await formButton.click();
  await expect(page).toHaveURL(new RegExp('/' + language + '/auth/login\\?registration=received$'));
  await expect(page.getByRole('status')).toBeVisible();
  await expect(confirmation).toHaveCount(0);
  await expect(page.locator('#code')).toHaveCount(0);
  expect(await page.evaluate(async () => (await fetch('/api/v1/identity/me')).status)).toBe(401);

  for (let attempt = 0; attempt < 2; attempt++) {
    await page.fill('#identifier', email);
    await page.fill('#password', password);
    await formButton.click();
    await expect(page.locator('dd bdi[dir=ltr]')).toHaveText(email);
    // The address reads left to right but starts at the same edge as its label.
    expect(
      await page.locator('dl').evaluate((list, rtl) => {
        const edge = (selector: string) => {
          const range = document.createRange();
          range.selectNodeContents(list.querySelector(selector)!);
          const box = range.getBoundingClientRect();
          return rtl ? box.right : box.left;
        };
        return Math.abs(edge('dt:nth-of-type(2)') - edge('bdi[dir=ltr]'));
      }, language === 'ar'),
    ).toBeLessThan(2);
    await expect(confirmation).toHaveCount(0);
    await expect(page.locator('#unconfirmed')).toHaveCount(0);
    const actor = await page.evaluate(
      async () => await (await fetch('/api/v1/identity/me')).json(),
    );
    expect(actor.emailConfirmed).toBe(false);
    expect(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth)).toBe(
      true,
    );
    await expect(page.locator('html')).toHaveAttribute('dir', language === 'ar' ? 'rtl' : 'ltr');
    await page.click('#logout');
    await expect(page).toHaveURL(/auth\/login$/);
  }
  expect(confirmationCalls).toEqual([]);
});
