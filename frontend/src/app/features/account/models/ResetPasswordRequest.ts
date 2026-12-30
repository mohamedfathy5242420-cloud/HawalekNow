import type { AccountType } from './account-type';
export interface ResetPasswordRequest {
  accountType: AccountType;
  email: string;
  code: string;
  newPassword: string;
}
