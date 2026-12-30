import { expect, test } from '@playwright/test';

test('@p11 lifecycle forms are bilingual, private and usable without horizontal scrolling', async ({
  page,
}) => {
  for (const language of ['en', 'ar']) {
    for (const path of ['forgot-password', 'reset-password', 'recover-account']) {
      const response = await page.goto('/' + language + '/auth/' + path);
      expect(response?.status()).toBe(200);
      expect(response?.headers()['x-robots-tag']).toBe('noindex');
      expect(response?.headers()['cache-control']).toContain('no-store');
      const html = await response!.text();
      expect(/<form|@example\.test|__Host-|requestToken|sessionId/i.test(html)).toBe(false);
      const email = page.locator('#email');
      await expect(email).toBeVisible();
      await expect(page.locator('html')).toHaveAttribute('dir', language === 'ar' ? 'rtl' : 'ltr');
      expect(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth)).toBe(
        true,
      );
      const type = page.locator('#accountType');
      expect(await type.evaluate((el) => el.getBoundingClientRect().height)).toBeGreaterThanOrEqual(
        44,
      );
      await expect(type.locator('option')).toHaveCount(path === 'recover-account' ? 2 : 3);
      await email.focus();
      await page.keyboard.press('Enter');
      await expect(email).toHaveAttribute('aria-invalid', 'true');
    }
  }
});
