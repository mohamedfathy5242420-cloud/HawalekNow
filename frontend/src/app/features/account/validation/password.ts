import { ValidatorFn } from '@angular/forms';

// PasswordRules uses Unicode White_Space and counts .NET runes.
export const hasNonWhitespace = /[^\p{White_Space}]/u;

// The API's ordinal case-insensitive blocklist contains only ASCII strings.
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
  const password = value as string;
  const characters = Array.from(password);
  const length = characters.length;
  const blocked =
    characters.every((character) => character.charCodeAt(0) < 128) &&
    common.has(password.toLowerCase());
  return length >= 8 && length <= 128 && hasNonWhitespace.test(password) && !blocked
    ? null
    : { weak: true };
};
