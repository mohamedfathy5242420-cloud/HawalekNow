import { ValidatorFn } from '@angular/forms';
import { email } from './email';
import { username } from './username';
export const identifier: ValidatorFn = (field) =>
  field.parent?.get('accountType')?.value === 'Merchant' && !username(field) ? null : email(field);
