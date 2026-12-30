import { FormControl, FormGroup, Validators, ValidatorFn } from '@angular/forms';
import { AccountType, PublicType } from './models/account-type';
import { email } from './validation/email';
import { identifier } from './validation/identifier';
import { username } from './validation/username';
import { hasNonWhitespace, newPassword } from './validation/password';

const text = (...validators: ValidatorFn[]) =>
  new FormControl('', { nonNullable: true, validators: [Validators.required, ...validators] });
const secret = (limit: number) =>
  text(Validators.pattern(hasNonWhitespace), Validators.maxLength(limit));
const accountType = <T extends AccountType>(type: T) =>
  new FormControl<T>(type, { nonNullable: true });
const mailbox = <T extends AccountType>(type: T) => ({
  accountType: accountType(type),
  email: text(email),
});
const code = () => text(Validators.pattern(/^[0-9]{6}$/));

export function registrationForm() {
  return new FormGroup({
    username: text(username),
    email: text(email),
    password: text(newPassword),
    acceptTerms: new FormControl(false, { nonNullable: true, validators: Validators.requiredTrue }),
  });
}
export function loginForm(type: AccountType) {
  const form = new FormGroup({
    accountType: accountType(type),
    identifier: text(identifier),
    password: secret(512),
  });
  form.controls.accountType.valueChanges.subscribe(() =>
    form.controls.identifier.updateValueAndValidity(),
  );
  return form;
}
export const requestForm = (type: AccountType) => new FormGroup(mailbox(type));
export const confirmForm = () => new FormGroup({ ...mailbox('Merchant'), code: code() });
export const resetForm = (type: AccountType) =>
  new FormGroup({ ...mailbox(type), code: code(), newPassword: text(newPassword) });
export const recoveryForm = (type: PublicType) => new FormGroup({ ...mailbox(type), code: code() });
export const deletionForm = () =>
  new FormGroup({
    password: secret(256),
    acknowledge: new FormControl(false, { nonNullable: true, validators: Validators.requiredTrue }),
  });
