import { request } from 'node:https';
import type { IncomingMessage, ServerResponse } from 'node:http';
import { apiOrigin, csrfPath, publicReads } from './app/core/http/api-paths';

// The test web host publishes only the five P10 GET contracts on the same origin.
export function relay(req: IncomingMessage, res: ServerResponse, url: URL) {
  if (req.method !== 'GET' || (!publicReads.has(url.pathname) && url.pathname !== csrfPath)) {
    res.writeHead(404).end();
    return;
  }
  const headers: Record<string, string> = { accept: 'application/json' };
  const id = req.headers['x-correlation-id'];
  if (typeof id === 'string' && /^[A-Za-z0-9_-]{1,64}$/.test(id)) headers['x-correlation-id'] = id;
  if (url.pathname === csrfPath && req.headers.cookie) headers['cookie'] = req.headers.cookie;
  const upstream = request(
    apiOrigin + url.pathname + url.search,
    { headers, timeout: 15000 },
    (response) => {
      const status = response.statusCode ?? 502;
      if (status >= 300 && status < 400) {
        response.resume();
        res.writeHead(502).end();
        return;
      }
      for (const key of ['content-type', 'x-correlation-id', 'retry-after']) {
        const value = response.headers[key];
        if (value) res.setHeader(key, value);
      }
      if (url.pathname === csrfPath && response.headers['set-cookie'])
        res.setHeader('set-cookie', response.headers['set-cookie']);
      res.writeHead(status);
      response.on('error', () => res.destroy()).pipe(res);
    },
  );
  upstream.on('timeout', () => upstream.destroy());
  upstream.on('error', () => {
    if (!res.headersSent) res.writeHead(503);
    res.end();
  });
  res.on('close', () => upstream.destroy());
  upstream.end();
}
