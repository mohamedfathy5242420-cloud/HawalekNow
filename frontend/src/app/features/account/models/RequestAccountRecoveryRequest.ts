import type { PublicType } from './account-type';
export interface RequestAccountRecoveryRequest {
  accountType: PublicType;
  email: string;
}
