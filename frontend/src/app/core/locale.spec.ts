import { TestBed } from '@angular/core/testing';
import { PrimeNG } from 'primeng/config';
import { it, expect } from 'vitest';
import { Locale } from './locale';
it('changes document and PrimeNG together, in both directions', () => {
  const locale = TestBed.inject(Locale);
  const prime = TestBed.inject(PrimeNG);
  locale.apply('en');
  expect(document.documentElement.dir).toBe('ltr');
  expect(prime.translation.emptyMessage).toBe('No options available.');
  locale.apply('ar');
  expect(document.documentElement.lang).toBe('ar');
  expect(document.documentElement.dir).toBe('rtl');
  expect(prime.translation.emptyMessage).toContain('خيارات');
});
