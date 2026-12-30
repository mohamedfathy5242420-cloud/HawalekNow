import type { AccountType } from './account-type';
export interface LoginRequest {
  accountType: AccountType;
  identifier: string;
  password: string;
}
