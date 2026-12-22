import { TestBed } from '@angular/core/testing';
import { it, expect } from 'vitest';
import { Choice } from './choice';
it('disables an empty choice, then displays a label for a selected ID', async () => {
  const f = TestBed.createComponent(Choice);
  for (const [key, val] of Object.entries({
    field: 'city',
    label: 'District',
    value: null,
    options: [],
    placeholder: 'Pick',
  })) {
    f.componentRef.setInput(key, val);
  }
  f.detectChanges();
  await f.whenStable();
  const el: HTMLElement = f.nativeElement;
  expect(el.querySelector('[role=combobox]')?.getAttribute('aria-disabled')).toBe('true');
  f.componentRef.setInput('options', [{ id: '1', name: 'Alexandria' }]);
  f.componentRef.setInput('value', '1');
  f.detectChanges();
  await f.whenStable();
  expect(el.textContent).toContain('Alexandria');
  expect(el.querySelector('label')?.htmlFor).toBe('city');
});
