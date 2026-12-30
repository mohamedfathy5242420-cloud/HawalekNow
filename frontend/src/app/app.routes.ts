import { inject } from '@angular/core';
import { Routes } from '@angular/router';
import { languages } from './core/language';
import { Locale } from './core/locale';
const missing = () => import('./shared/not-found').then((m) => m.NotFound);
export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'ar' },
  ...languages.map((lang) => ({
    path: lang,
    resolve: { language: () => inject(Locale).apply(lang) },
    children: [
      {
        path: '',
        pathMatch: 'full' as const,
        loadComponent: () => import('./features/home/home').then((m) => m.Home),
      },
      {
        path: 'terms',
        loadComponent: () => import('./features/account/policy').then((m) => m.Policy),
        data: { policy: 'terms' },
      },
      {
        path: 'privacy',
        loadComponent: () => import('./features/account/policy').then((m) => m.Policy),
        data: { policy: 'privacy' },
      },
      {
        path: 'auth',
        loadChildren: () => import('./features/account/auth-routes').then((m) => m.authRoutes),
      },
      {
        path: 'account',
        loadChildren: () =>
          import('./features/account/private-routes').then((m) => m.privateRoutes),
      },
      {
        path: 'admin/login',
        loadComponent: () => import('./features/account/login').then((m) => m.Login),
        data: { admin: true },
      },
      {
        path: 'admin/account',
        loadChildren: () => import('./features/account/private-routes').then((m) => m.adminRoutes),
      },
      { path: '404', loadComponent: missing },
      { path: '**', loadComponent: missing },
    ],
  })),
  { path: '**', resolve: { language: () => inject(Locale).apply('ar') }, loadComponent: missing },
];
