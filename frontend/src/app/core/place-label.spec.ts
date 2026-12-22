import { expect, it } from 'vitest';
import { arabicPlaceLabel } from './place-label';
import spacedNames from './place-spacing.ar.json';

it.each([
  ['المطريةالبحرية', 'المطرية البحرية'],
  ['قسم ثانمدينةنصر', 'قسم ثان مدينة نصر'],
  ['معاديالسراياتالغربية', 'معادي السرايات الغربية'],
  ['مدينة كفرالدوار', 'مدينة كفر الدوار'],
  ['شجرةمريم', 'شجرة مريم'],
  ['العرب', 'العرب'],
  ['الشرقية', 'الشرقية'],
  ['قسم  عين شمس', 'قسم عين شمس'],
  ['اسممستجد', 'اسممستجد'],
])('inserts spaces in known place labels only: %s', (source, label) => {
  expect(arabicPlaceLabel(source)).toBe(label);
});

it('keeps every letter and cannot change a label again on re-render', () => {
  const compact = spacedNames.map((name) => name.replaceAll(' ', ''));
  expect(new Set(compact).size).toBe(compact.length);
  expect(compact.map(arabicPlaceLabel)).toEqual(spacedNames);
  expect(spacedNames.map(arabicPlaceLabel)).toEqual(spacedNames);
});
