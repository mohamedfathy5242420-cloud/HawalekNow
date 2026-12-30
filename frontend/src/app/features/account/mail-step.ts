import { Injectable } from '@angular/core';
import { AccountType } from './models/account-type';

// Pass only a mailbox to the next screen in this tab. No navigation history or storage.
@Injectable({ providedIn: 'root' })
export class MailStep {
  private entry?: { email: string; accountType: AccountType; sentAt: number };
  set(email: string, accountType: AccountType) {
    this.entry = { email, accountType, sentAt: Date.now() };
  }
  take() {
    const data = this.entry;
    this.entry = undefined;
    return data;
  }
}
