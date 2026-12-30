import type { AccountType } from './account-type';
export interface VerifyEmailCodeRequest {
  accountType: AccountType;
  email: string;
  code: string;
}
