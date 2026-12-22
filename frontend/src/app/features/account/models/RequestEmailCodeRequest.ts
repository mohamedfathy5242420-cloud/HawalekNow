import type { AccountType } from './account-type';
export interface RequestEmailCodeRequest {
  accountType: AccountType;
  email: string;
}
