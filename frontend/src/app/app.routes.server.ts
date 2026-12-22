import { RenderMode, ServerRoute } from '@angular/ssr';
import { languages } from './core/language';
export const serverRoutes: ServerRoute[] = [
  ...languages.flatMap<ServerRoute>((lang) => [
    { path: lang, renderMode: RenderMode.Server },
    { path: lang + '/404', renderMode: RenderMode.Prerender },
    { path: lang + '/terms', renderMode: RenderMode.Prerender },
    { path: lang + '/privacy', renderMode: RenderMode.Prerender },
    ...['account', 'auth', 'merchant', 'admin'].map<ServerRoute>((section) => ({
      path: lang + '/' + section + '/**',
      renderMode: RenderMode.Client,
      headers: { 'X-Robots-Tag': 'noindex', 'Cache-Control': 'no-store' },
    })),
  ]),
  { path: '**', renderMode: RenderMode.Server },
];
