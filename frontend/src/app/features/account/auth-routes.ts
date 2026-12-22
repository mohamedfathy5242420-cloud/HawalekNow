import { Routes } from '@angular/router';
import { Register } from './register';
import { Confirm } from './confirm';
import { Login } from './login';
import { ForgotPassword } from './forgot-password';
import { ResetPassword } from './reset-password';
import { RecoverAccount } from './recover-account';
export const authRoutes: Routes = [
  { path: 'register/customer', component: Register, data: { type: 'Customer' } },
  { path: 'register/merchant', component: Register, data: { type: 'Merchant' } },
  { path: 'forgot-password', component: ForgotPassword },
  { path: 'reset-password', component: ResetPassword },
  { path: 'recover-account', component: RecoverAccount },
  { path: 'login', component: Login },
  { path: 'confirm-email', component: Confirm },
];
