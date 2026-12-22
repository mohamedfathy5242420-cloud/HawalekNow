import { AccountType } from './account-type';
export interface SessionActor {
  userId: string;
  sessionId: string;
  accountType: AccountType;
  emailConfirmed: boolean;
}
