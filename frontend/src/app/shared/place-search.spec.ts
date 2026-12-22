import { expect, it } from 'vitest';
import { matchesPlaceName } from './place-search';

it.each([
  ['قسم مصرالجديدة', 'مصر الجديدة'],
  ['دارالسلام', 'دار السّلام'],
  ['قسم المعادي', 'المعادى'],
  ['الاسكندرية', 'إسكندريه'],
  ['قسم 15 مايو', '١٥ مايو'],
  ['Dar al-Salam', 'AL SALAM'],
])('matches %s when searching for %s', (name, query) => {
  expect(matchesPlaceName(name, query)).toBe(true);
});

it('does not turn partial word overlap into a different place', () => {
  expect(matchesPlaceName('قسم السلام', 'دار السلام')).toBe(false);
  expect(matchesPlaceName('الزهراء', 'زهراء المعادي')).toBe(false);
});
