import { ValidatorFn } from '@angular/forms';
export const email: ValidatorFn = ({ value }) => {
  const address = String(value);
  // Let the server make the final MailAddress decision, including international addresses.
  return address.length <= 254 &&
    !Array.from(address).some((c) => c.charCodeAt(0) < 32 || c.charCodeAt(0) === 127) &&
    /^[^\s@<>]+@[^\s@<>]+$/u.test(address)
    ? null
    : { email: true };
};
