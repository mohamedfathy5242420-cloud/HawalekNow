import {
  confirmForm,
  deletionForm,
  loginForm,
  recoveryForm,
  registrationForm,
  requestForm,
  resetForm,
} from './account-forms';
import { describe, expect, it } from 'vitest';
describe('identity inputs', () => {
  it('requires a separate opt-in and ASCII username', () => {
    const f = registrationForm();
    f.patchValue({ email: 'demo@example.test', password: '🎯'.repeat(8), username: 'a_3' });
    expect(f.valid).toBe(false);
    f.controls.acceptTerms.setValue(true);
    expect(f.valid).toBe(true);
    for (const username of ['ab', 'ولد', 'a'.repeat(65), 'a b']) {
      f.controls.username.setValue(username);
      expect(f.invalid).toBe(true);
    }
  });
  it('shares code-point and common-password rules with reset', () => {
    for (const field of [
      registrationForm().controls.password,
      resetForm('Customer').controls.newPassword,
      resetForm('Merchant').controls.newPassword,
      resetForm('Admin').controls.newPassword,
    ]) {
      for (const invalid of [
        ' '.repeat(8),
        '\u0085'.repeat(8),
        '🎯'.repeat(7),
        'x7M!u2P',
        'أ'.repeat(129),
        'PasswordPassword',
      ]) {
        field.setValue(invalid);
        expect(field.invalid).toBe(true);
      }
      for (const valid of ['x7M!u2Pq', '🎯'.repeat(8), '🎯'.repeat(128), '\ufeff'.repeat(8)]) {
        field.setValue(valid);
        expect(field.valid).toBe(true);
      }
    }
  });
  it('validates existing passwords at sign-in without applying creation rules', () => {
    const password = loginForm('Customer').controls.password;
    for (const existing of ['x', '24681035', 'PasswordPassword', '\ufeff']) {
      password.setValue(existing);
      expect(password.valid).toBe(true);
    }
    for (const invalid of ['', '\u0085', 'x'.repeat(513)]) {
      password.setValue(invalid);
      expect(password.invalid).toBe(true);
    }
  });
  it('accepts username only for merchants even after changing type', () => {
    const f = loginForm('Merchant');
    f.patchValue({ identifier: 'demo', password: 'x' });
    expect(f.valid).toBe(true);
    for (const type of ['Admin', 'Customer'] as const) {
      f.controls.accountType.setValue(type);
      expect(f.invalid).toBe(true);
    }
    f.controls.identifier.setValue('demo@example.test');
    expect(f.valid).toBe(true);
  });
  it('keeps code as six ASCII digits including leading zeroes', () => {
    const confirmation = confirmForm();
    expect(confirmation.controls.accountType.value).toBe('Merchant');
    for (const form of [confirmation, resetForm('Customer'), recoveryForm('Customer')]) {
      for (const code of ['12345', '١٢٣٤٥٦', '1234567', '']) {
        form.controls.code.setValue(code);
        expect(form.controls.code.invalid).toBe(true);
      }
      form.controls.code.setValue('000000');
      expect(form.controls.code.valid).toBe(true);
    }
  });
  it('rejects display names, controls and oversized input', () => {
    const f = requestForm('Customer');
    for (const email of ['Name <test@example.test>', 'a@@b', 'a\n@b', 'a'.repeat(254) + '@b']) {
      f.controls.email.setValue(email);
      expect(f.invalid).toBe(true);
    }
  });
  it('requires explicit acknowledgement and a bounded current password', () => {
    const f = deletionForm();
    f.controls.password.setValue('x');
    expect(f.invalid).toBe(true);
    f.controls.acknowledge.setValue(true);
    expect(f.valid).toBe(true);
    f.controls.password.setValue('a'.repeat(257));
    expect(f.invalid).toBe(true);
  });
});
