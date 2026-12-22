import { expect, test } from '@playwright/test';
test('@p10 skip link and keyboard return from a missing link', async ({ page }) => {
  await page.goto('/ar/not-here');
  await expect(page.locator('html')).toHaveAttribute('data-interactive', 'true');
  await page.keyboard.press('Tab');
  await expect(page.locator('.skip')).toBeFocused();
  await page.keyboard.press('Enter');
  await page.keyboard.press('Tab');
  await expect(page.locator('main a')).toBeFocused();
  await page.keyboard.press('Enter');
  await expect(page).toHaveURL(/\/ar$/);
  await expect(page.locator('.hero img')).toBeVisible();
  expect(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth)).toBe(true);
});
