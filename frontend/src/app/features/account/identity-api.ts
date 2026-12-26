import { PrivateReads } from './private-reads';
import { AccountSession } from './models/AccountSession';
import { switchMap, throwError, Observable, tap } from 'rxjs';
import { ApiFailure } from '../../core/http/api-failure';
import { HttpErrorResponse } from '@angular/common/http';
import { RequestEmailCodeRequest } from './models/RequestEmailCodeRequest';
import { VerifyEmailCodeRequest } from './models/VerifyEmailCodeRequest';
import { LoginRequest } from './models/LoginRequest';
import { SessionActor } from './models/SessionActor';
import { CustomerProfile } from './models/CustomerProfile';
import { MerchantAccount } from './models/MerchantAccount';
import { DeleteAccountRequest } from './models/DeleteAccountRequest';
import { RequestPasswordResetRequest } from './models/RequestPasswordResetRequest';
import { ResetPasswordRequest } from './models/ResetPasswordRequest';
import { RequestAccountRecoveryRequest } from './models/RequestAccountRecoveryRequest';
import { RecoverAccountRequest } from './models/RecoverAccountRequest';
import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { RegisterCustomerRequest } from './models/RegisterCustomerRequest';
import { RegisterMerchantRequest } from './models/RegisterMerchantRequest';

@Injectable({ providedIn: 'root' })
export class IdentityApi {
  private http = inject(HttpClient);
  private reads = inject(PrivateReads);
  private base = '/api/v1/identity/';
  registerCustomer(input: RegisterCustomerRequest) {
    return this.http.post<void>(this.base + 'customers/register', input);
  }
  registerMerchant(input: RegisterMerchantRequest) {
    return this.http.post<void>(this.base + 'merchants/register', input);
  }
  requestEmail(input: RequestEmailCodeRequest) {
    return this.http.post<void>(this.base + 'email/request', input);
  }
  verifyEmail(input: VerifyEmailCodeRequest) {
    return this.http.post<void>(this.base + 'email/verify', input);
  }
  login(input: LoginRequest) {
    return this.http
      .post<void>(this.base + 'login', input)
      .pipe(tap(() => this.reads.clearRotationMarker()));
  }
  me() {
    return this.reads.get<SessionActor>(this.base + 'me');
  }
  customer() {
    return this.reads.get<CustomerProfile>(this.base + 'customer-profile');
  }
  merchant() {
    return this.reads.get<MerchantAccount>('/api/v1/merchants/account');
  }
  admin() {
    return this.reads.get<SessionActor>(this.base + 'admin/session');
  }
  sessions() {
    return this.reads.get<AccountSession[]>(this.base + 'sessions');
  }
  private owned(actor: SessionActor, operation: () => Observable<void>) {
    return this.me().pipe(
      switchMap((current) =>
        current.sessionId === actor.sessionId && current.userId === actor.userId
          ? operation()
          : throwError(() => new ApiFailure(new HttpErrorResponse({ status: 409 }))),
      ),
    );
  }
  revoke(actor: SessionActor, id: string) {
    return this.owned(actor, () => this.http.delete<void>(this.base + 'sessions/' + id));
  }
  logout(actor: SessionActor, all: boolean) {
    return this.owned(actor, () =>
      this.http.post<void>(this.base + (all ? 'logout-all' : 'logout'), null),
    );
  }
  requestPassword(input: RequestPasswordResetRequest) {
    return this.http.post<void>(this.base + 'password/request', input);
  }
  reset(input: ResetPasswordRequest) {
    return this.http.post<void>(this.base + 'password/reset', input);
  }
  requestRecovery(input: RequestAccountRecoveryRequest) {
    return this.http.post<void>(this.base + 'recovery/request', input);
  }
  recover(input: RecoverAccountRequest) {
    return this.http.post<void>(this.base + 'recovery/verify', input);
  }
  deleteAccount(actor: SessionActor, body: DeleteAccountRequest) {
    return this.owned(actor, () => this.http.delete<void>(this.base + 'account', { body }));
  }
}
