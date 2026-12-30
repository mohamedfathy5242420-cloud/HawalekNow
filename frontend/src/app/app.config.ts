import {
  provideHttpClient,
  withFetch,
  withInterceptors,
  withXsrfConfiguration,
} from '@angular/common/http';
import { apiInterceptor } from './core/http/api-interceptor';
import { ApplicationConfig, provideZonelessChangeDetection } from '@angular/core';
import {
  provideClientHydration,
  withEventReplay,
  withNoHttpTransferCache,
} from '@angular/platform-browser';
import { provideRouter, withRouterConfig } from '@angular/router';
import { providePrimeNG } from 'primeng/config';
import Aura from '@primeuix/themes/aura';
import { routes } from './app.routes';
export const config: ApplicationConfig = {
  providers: [
    provideZonelessChangeDetection(),
    provideHttpClient(
      withFetch(),
      withXsrfConfiguration({ cookieName: '__Host-HawalekNow.Csrf', headerName: 'X-CSRF-TOKEN' }),
      withInterceptors([apiInterceptor]),
    ),
    provideRouter(routes, withRouterConfig({ onSameUrlNavigation: 'reload' })),
    providePrimeNG({ theme: { preset: Aura, options: { darkModeSelector: false } } }),
    provideClientHydration(withEventReplay(), withNoHttpTransferCache()),
  ],
};
