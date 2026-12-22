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
}
