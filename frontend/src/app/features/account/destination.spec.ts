import { it, expect } from 'vitest';
import { destination } from './destination';
it('only returns to an exact account path for the current language and role', () => {
  expect(destination('ar', false, '/ar/account/sessions')).toBe('/ar/account/sessions');
  for (const path of [
    '//example.test',
    'https://example.test',
    '/en/account/sessions',
    '/ar/account/sessions?to=//example.test',
    '/ar/admin/account/sessions',
    '/ar/../account/sessions',
    '/ar/account/%2fsessions',
  ])
    expect(destination('ar', false, path)).toBe('/ar/account');
});
