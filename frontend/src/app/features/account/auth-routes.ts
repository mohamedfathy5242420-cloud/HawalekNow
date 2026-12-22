import { Routes } from '@angular/router';
import { Register } from './register';
import { Confirm } from './confirm';
import { Login } from './login';
export const authRoutes: Routes = [
  { path: 'register/customer', component: Register, data: { type: 'Customer' } },
  { path: 'register/merchant', component: Register, data: { type: 'Merchant' } },
  { path: 'login', component: Login },
  { path: 'confirm-email', component: Confirm },
];
