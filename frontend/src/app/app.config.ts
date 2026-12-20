import {ApplicationConfig,provideZonelessChangeDetection} from '@angular/core';
import {provideClientHydration,withEventReplay,withNoHttpTransferCache} from '@angular/platform-browser';
import {provideRouter} from '@angular/router';
import {routes} from './app.routes';
export const config:ApplicationConfig = {providers:[
 provideZonelessChangeDetection(), provideRouter(routes),
 provideClientHydration(withEventReplay(),withNoHttpTransferCache())
]};
