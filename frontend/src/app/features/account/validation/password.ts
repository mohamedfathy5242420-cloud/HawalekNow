import { ValidatorFn } from '@angular/forms';

// Mirror the development API's common-password list. Count Unicode code points, not UTF-16 units.
const common = new Set([
  'passwordpassword',
  'password123456789',
  '123456789012345',
  '1234567890123456',
  'qwertyuiopasdfgh',
  'letmeinletmeinletmein',
  'administrator123',
  'aaaaaaaaaaaaaaa',
]);
export const newPassword: ValidatorFn = ({ value }) => {
  const length = Array.from(value as string).length;
  return length >= 15 && length <= 128 && value.trim() && !common.has(value.toLowerCase())
    ? null
    : { weak: true };
};
