import { Routes } from '@angular/router';
import { Register } from './register';
import { Confirm } from './confirm';
export const authRoutes: Routes = [
  { path: 'register/customer', component: Register, data: { type: 'Customer' } },
  { path: 'register/merchant', component: Register, data: { type: 'Merchant' } },
  { path: 'confirm-email', component: Confirm },
];
