import type { PublicType } from './account-type';
export interface RecoverAccountRequest {
  accountType: PublicType;
  email: string;
  code: string;
}
