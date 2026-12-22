import { test, expect, Page } from '@playwright/test';
import { execFileSync } from 'node:child_process';
import { resolve } from 'node:path';

async function choose(page: Page, index: number, name: string) {
  const field = page.getByRole('combobox').nth(index);
  await expect(field).toHaveAttribute('aria-disabled', 'false');
  await field.click();
  await page.getByRole('option', { name, exact: true }).click();
}

test('@p10 real activities, cascading options, language, persistence, empty lists and reset', async ({
  page,
}) => {
  const errors: string[] = [];
  page.on('pageerror', (error) => errors.push(error.name));
  const response = await page.goto('/ar');
  const html = await response!.text();
  expect(html.includes('إلكترونيات وموبايلات')).toBe(true);
  await expect(page.getByRole('listitem')).toHaveCount(4);
  await expect(page.getByRole('combobox').nth(1)).toHaveAttribute('aria-disabled', 'true');
  const cities = page.waitForResponse((r) => r.url().includes('/locations/cities?') && r.ok());
  await choose(page, 0, 'القاهرة');
  const parent = new URL((await cities).url()).searchParams.get('governorateId');
  expect(parent).toBeTruthy();
  const areas = page.waitForResponse((r) => r.url().includes('/locations/areas?') && r.ok());
  await choose(page, 1, 'قسم المعادي');
  const query = new URL((await areas).url()).searchParams;
  expect(query.get('governorateId')).toBe(parent);
  expect(query.get('cityId')).toBeTruthy();
  const field = page.getByRole('combobox').last();
  await expect(field).toHaveAttribute('aria-disabled', 'false');
  await field.focus();
  await page.keyboard.press('ArrowDown');
  const filter = page.getByRole('searchbox', { name: 'ابحث في المنطقة' });
  await expect(filter).toBeFocused();
  await expect(page.getByRole('option', { name: 'معادي الخبيري الشرقية' })).toBeVisible();
  // Home now moves the caret in the filter. ArrowDown focuses the first result.
  await filter.press('Home');
  await filter.press('ArrowDown');
  await filter.press('Enter');
  await expect(page.getByText('تم حفظ المنطقة على هذا الجهاز')).toBeVisible();
  const stored = () => page.evaluate(() => localStorage.getItem('hn-place'));
  const saved = await stored();
  expect(JSON.parse(saved!).area).toBeTruthy();
  await page.getByRole('link', { name: 'English' }).click();
  await expect(page.getByText('Area saved on this device')).toBeVisible();
  await expect(page.locator('app-choice').nth(1)).toContainText('Maadi');
  await page.reload();
  await expect(page.getByText('Area saved on this device')).toBeVisible();
  expect(await stored()).toBe(saved);
  expect(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth)).toBe(true);
  await choose(page, 1, 'Zemam Out');
  await expect(page.getByText(/No areas are available/)).toBeVisible();
  expect(JSON.parse((await stored())!).area).toBeNull();
  await choose(page, 0, 'Giza');
  await expect(page.locator('app-choice').nth(1)).toContainText('Choose a district');
  expect(JSON.parse((await stored())!).city).toBeNull();
  await page.getByRole('button', { name: 'Clear selection' }).click();
  expect(await stored()).toBeNull();
  await expect(page.getByRole('combobox').nth(1)).toHaveAttribute('aria-disabled', 'true');
  expect(errors).toEqual([]);
});

function service(action: 'api-stop' | 'api-start') {
  const shell = process.env['P10_PWSH'] || 'pwsh';
  execFileSync(shell, ['-NoProfile', '-File', resolve('dev.ps1'), action], {
    timeout: 180000,
    windowsHide: true,
    stdio: 'inherit',
  });
}

test('@p10 retry a real outage without losing the saved parent', async ({ page }) => {
  test.setTimeout(280000);
  await page.goto('/en');
  await choose(page, 0, 'Cairo');
  await expect(page.getByRole('combobox').nth(1)).toHaveAttribute('aria-disabled', 'false');
  try {
    service('api-stop');
    await page.reload();
    await expect(page.getByRole('button', { name: 'Try again' })).toHaveCount(2);
  } finally {
    service('api-start');
  }
  for (const button of await page
    .getByRole('button', { name: 'Try again' })
    .all()
    .then((list) => list.reverse()))
    await button.click();
  await expect(page.getByRole('listitem')).toHaveCount(4);
  await expect(page.locator('app-choice').first()).toContainText('Cairo');
});
