import type { AccountType } from './account-type';
export interface RequestPasswordResetRequest {
  accountType: AccountType;
  email: string;
}
