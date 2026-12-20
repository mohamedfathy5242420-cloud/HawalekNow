import { BootstrapContext, bootstrapApplication } from '@angular/platform-browser';
import { provideServerRendering, withRoutes } from '@angular/ssr';
import { mergeApplicationConfig } from '@angular/core';
import { App } from './app/app';
import { config } from './app/app.config';
import { serverRoutes } from './app/app.routes.server';

export default (context: BootstrapContext) =>
  bootstrapApplication(
    App,
    mergeApplicationConfig(config, {
      providers: [provideServerRendering(withRoutes(serverRoutes))],
    }),
    context,
  );
