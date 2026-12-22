import { relay } from './proxy';
import {
  AngularNodeAppEngine,
  createNodeRequestHandler,
  isMainModule,
  writeResponseToNodeResponse,
} from '@angular/ssr/node';
import { createServer } from 'node:https';
import { readFileSync } from 'node:fs';
import { readFile } from 'node:fs/promises';
import { join, extname } from 'node:path';

const engine = new AngularNodeAppEngine();
const browser = join(import.meta.dirname, '../browser');
const host = '127.0.0.1:4443';
const types: Record<string, string> = {
  '.js': 'text/javascript',
  '.css': 'text/css',
  '.woff2': 'font/woff2',
  '.svg': 'image/svg+xml',
};

export const reqHandler = createNodeRequestHandler(async (req, res) => {
  try {
    const raw = req.url ?? '/';
    res.setHeader('Cache-Control', 'no-store');
    res.setHeader('X-Content-Type-Options', 'nosniff');
    res.setHeader('Referrer-Policy', 'no-referrer');
    if (
      req.headers.host !== host ||
      !raw.startsWith('/') ||
      raw.startsWith('//') ||
      raw.includes('\\')
    ) {
      res.writeHead(400).end();
      return;
    }
    const url = new URL(raw, 'https://' + host);
    const path = url.pathname;
    if (path.startsWith('/api/')) {
      relay(req, res, url);
      return;
    }
    if (req.method !== 'GET' && req.method !== 'HEAD') {
      res.writeHead(405).end();
      return;
    }
    if (path === '/') {
      const language = /(?:^|; *)hn-lang=en(?:;|$)/.test(req.headers.cookie ?? '') ? 'en' : 'ar';
      res.writeHead(302, { Location: '/' + language }).end();
      return;
    }
    const mime = types[extname(path)];
    if (mime && /^\/(?:media\/)?[a-zA-Z0-9_.-]+$/.test(path)) {
      const bytes = await readFile(join(browser, path)).catch(() => null);
      if (!bytes) {
        res.writeHead(404).end();
        return;
      }
      res.writeHead(200, { 'Content-Type': mime }).end(bytes);
      return;
    }
    // Only the route goes into Angular. No incoming headers, cookies or search parameters.
    const response = await engine.handle(new Request('https://' + host + path));
    if (!response) {
      res.writeHead(404).end();
      return;
    }
    const route = path.replace(/^\/(ar|en)\//, '').replace(/\/$/, '');
    const known =
      /^\/(ar|en)\//.test(path) &&
      [
        'terms',
        'privacy',
        'auth/register/customer',
        'auth/register/merchant',
        'auth/confirm-email',
        'auth/login',
        'auth/forgot-password',
        'auth/reset-password',
        'auth/recover-account',
        'admin/login',
        'account',
        'admin/account',
        'account/sessions',
        'admin/account/sessions',
      ].includes(route);
    if (!/^\/(ar|en)\/?$/.test(path) && !known) {
      response.headers.set('X-Robots-Tag', 'noindex');
      await writeResponseToNodeResponse(
        new Response(response.body, { status: 404, headers: response.headers }),
        res,
      );
      return;
    }
    await writeResponseToNodeResponse(response, res);
  } catch {
    if (!res.headersSent) res.writeHead(500);
    res.end();
  }
});

if (isMainModule(import.meta.url)) {
  const state = process.env['P10_STATE'];
  if (!state) throw new Error('Use frontend/dev.ps1 start');
  createServer(
    {
      cert: readFileSync(join(state, 'localhost.pem')),
      key: readFileSync(join(state, 'localhost.key')),
    },
    reqHandler,
  ).listen(4443, '127.0.0.1');
}
