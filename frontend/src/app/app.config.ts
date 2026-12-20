import {ApplicationConfig,provideZonelessChangeDetection} from '@angular/core';
import {provideClientHydration,withEventReplay,withNoHttpTransferCache} from '@angular/platform-browser';
import {provideRouter} from '@angular/router';
import {providePrimeNG} from 'primeng/config';
import Aura from '@primeuix/themes/aura';
import {routes} from './app.routes';
export const config:ApplicationConfig = {providers:[
 provideZonelessChangeDetection(), provideRouter(routes),
 providePrimeNG({theme:{preset:Aura, options:{darkModeSelector:false}}}),
 provideClientHydration(withEventReplay(),withNoHttpTransferCache())
]};
