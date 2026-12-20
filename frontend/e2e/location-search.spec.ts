import { test, expect, Page } from '@playwright/test';

async function openList(page: Page, label: string, search: string) {
  const field = page.getByRole('combobox', { name: label, exact: true });
  await expect(field).toHaveAttribute('aria-disabled', 'false');
  await field.click();
  const box = page.getByRole('searchbox', { name: search, exact: true });
  await expect(box).toBeFocused();
  await expect(box).toHaveValue('');
  return box;
}

test('@p10 filter all three lists, clear a miss and keep the real selection', async ({ page }) => {
  await page.goto('/ar');
  const governorate = await openList(page, 'المحافظة', 'ابحث في المحافظة');
  await expect(page.getByText('النتائج 27 من 27')).toBeVisible();
  await governorate.fill('القاهره');
  await page.getByRole('option', { name: 'القاهرة', exact: true }).click();
  const district = await openList(page, 'الحي', 'ابحث في الحي');
  await expect(page.getByText('النتائج 42 من 42')).toBeVisible();
  await district.fill('مصر الجديدة');
  await expect(page.getByRole('option', { name: 'قسم مصرالجديدة' })).toBeVisible();
  await district.fill('المعادى');
  await page.getByRole('option', { name: 'قسم المعادي', exact: true }).click();
  const area = await openList(page, 'المنطقة', 'ابحث في المنطقة');
  await area.fill('zzzzzz');
  await expect(page.getByText('لا توجد نتائج مطابقة. جرّب اسمًا آخر.').first()).toBeVisible();
  await area.fill('السرايات الشرقية');
  await expect(page.getByText('النتائج 1 من 5')).toBeVisible();
  await area.press('ArrowDown');
  await area.press('Enter');
  await expect(page.getByText('تم حفظ المنطقة على هذا الجهاز')).toBeVisible();
  const reopened = await openList(page, 'المنطقة', 'ابحث في المنطقة');
  await expect(page.getByText('النتائج 5 من 5')).toBeVisible();
  await reopened.press('Escape');
  await expect(page.getByText('تم حفظ المنطقة على هذا الجهاز')).toBeVisible();
  await page.getByRole('link', { name: 'English' }).click();
  await expect(page.getByText('Area saved on this device')).toBeVisible();
  const districtEn = await openList(page, 'District', 'Search District');
  await districtEn.fill('MAADI');
  await expect(page.getByRole('option', { name: 'Maadi', exact: true })).toBeVisible();
  expect(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth)).toBe(true);
});
