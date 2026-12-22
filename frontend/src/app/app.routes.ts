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
      { path: '404', loadComponent: missing },
      { path: '**', loadComponent: missing },
    ],
  })),
  { path: '**', resolve: { language: () => inject(Locale).apply('ar') }, loadComponent: missing },
];
