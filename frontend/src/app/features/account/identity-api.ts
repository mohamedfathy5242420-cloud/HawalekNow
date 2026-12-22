import { RequestEmailCodeRequest } from './models/RequestEmailCodeRequest';
import { VerifyEmailCodeRequest } from './models/VerifyEmailCodeRequest';
import { LoginRequest } from './models/LoginRequest';
import { SessionActor } from './models/SessionActor';
import { CustomerProfile } from './models/CustomerProfile';
import { MerchantAccount } from './models/MerchantAccount';
import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { RegisterCustomerRequest } from './models/RegisterCustomerRequest';
import { RegisterMerchantRequest } from './models/RegisterMerchantRequest';

@Injectable({ providedIn: 'root' })
export class IdentityApi {
  private http = inject(HttpClient);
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
    return this.http.post<void>(this.base + 'login', input);
  }
  me() {
    return this.http.get<SessionActor>(this.base + 'me');
  }
  customer() {
    return this.http.get<CustomerProfile>(this.base + 'customer-profile');
  }
  merchant() {
    return this.http.get<MerchantAccount>('/api/v1/merchants/account');
  }
  admin() {
    return this.http.get<SessionActor>(this.base + 'admin/session');
  }
}
