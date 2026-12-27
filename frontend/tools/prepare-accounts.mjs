import { existsSync, writeFileSync } from 'node:fs';
import { randomBytes, randomUUID } from 'node:crypto';
import { join } from 'node:path';
import { firefox } from 'playwright';
import { Mailbox } from '../e2e/mailbox.ts';
import { site, state, prepareBrowser } from './browser.mjs';

const file = join(state, 'p11-review.json');
async function prepare(browser, role) {
  const username = 'p11' + randomUUID().replaceAll('-', '');
  const email = username + '@example.test';
  const password = randomBytes(18).toString('base64url');
  const inbox = new Mailbox(email);
  const page = await browser.newPage({ baseURL: site });
  page.setDefaultTimeout(30000);
  await page.goto('/en/auth/register/' + role.toLowerCase());
  await page.fill('#username', username);
  await page.fill('#email', email);
  await page.fill('#password', password);
  await page.check('#terms');
  await page.locator('button[type=submit]').click();
  if (role === 'Customer') {
    await page.waitForURL('**/auth/login?registration=received');
    await page.goto('/en/auth/confirm-email');
    await page.fill('#email', email);
    await page.click('#resend');
  }
  await page.waitForURL('**/auth/confirm-email');
  await page.fill('#code', await inbox.next());
  await page.locator('button[type=submit]').click();
  await page.locator('.success').waitFor();
  await page.goto('/en/auth/login');
  await page.selectOption('#accountType', role);
  await page.fill('#identifier', email);
  await page.fill('#password', password);
  await page.locator('button[type=submit]').click();
  await page
    .locator(role === 'Customer' ? 'dd' : '#merchant-status')
    .first()
    .waitFor();
  await page.click('#logout');
  await page.waitForURL('**/auth/login');
  await page.close();
  return { username, email, password };
}

async function run() {
  if (existsSync(file)) {
    console.log('Existing review file preserved. No changes to accounts.');
    return;
  }
  prepareBrowser();
  const browser = await firefox.launch();
  try {
    const customer = await prepare(browser, 'Customer');
    const merchant = await prepare(browser, 'Merchant');
    writeFileSync(file, JSON.stringify({ customer, merchant }, null, 2), {
      mode: 0o600,
      flag: 'wx',
    });
    console.log('Confirmed both demo accounts. Open tmp/p10/private/p11-review.json locally.');
  } finally {
    await browser.close();
  }
}
run().catch(() => {
  console.error(
    'Review setup failed. Check dev.ps1 status, the API rate window and Mailpit before retrying.',
  );
  process.exitCode = 1;
});
