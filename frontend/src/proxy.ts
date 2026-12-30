import { request } from 'node:https';
import type { IncomingMessage, ServerResponse } from 'node:http';
import { apiOrigin, csrfPath, publicReads, siteOrigin } from './app/core/http/api-paths';

const identityPosts = new Set([
  'customers/register',
  'merchants/register',
  'email/request',
  'email/verify',
  'login',
  'logout',
  'logout-all',
  'refresh',
  'password/request',
  'password/reset',
  'recovery/request',
  'recovery/verify',
]);
function permitted(method: string, path: string) {
  const identity = path.startsWith('/api/v1/identity/')
    ? path.slice('/api/v1/identity/'.length)
    : '';
  if (method === 'DELETE')
    return (
      identity === 'account' ||
      /^sessions\/[\da-f]{8}-(?:[\da-f]{4}-){3}[\da-f]{12}$/i.test(identity)
    );
  if (method === 'POST') return identityPosts.has(identity);
  return (
    method === 'GET' &&
    (publicReads.has(path) ||
      path === csrfPath ||
      ['me', 'customer-profile', 'admin/session', 'sessions'].includes(identity) ||
      path === '/api/v1/merchants/account')
  );
}
export function relay(req: IncomingMessage, res: ServerResponse, url: URL) {
  const method = req.method ?? '';
  const write = method !== 'GET';
  const privateCall = !publicReads.has(url.pathname);
  if (!permitted(method, url.pathname) || (privateCall && url.search)) {
    res.writeHead(404).end();
    return;
  }
  const headers: Record<string, string> = { accept: 'application/json' };
  const id = req.headers['x-correlation-id'];
  if (typeof id === 'string' && /^[A-Za-z0-9_-]{1,64}$/.test(id)) headers['x-correlation-id'] = id;
  if (privateCall && req.headers.cookie) {
    headers['cookie'] = req.headers.cookie
      .split(/; */)
      .filter((c) => /^__Host-HawalekNow\.(Csrf|Access|Refresh|Analytics)=/.test(c))
      .join('; ');
  }
  if (write) {
    const csrf = req.headers['x-csrf-token'];
    if (req.headers.origin !== siteOrigin || typeof csrf !== 'string' || !csrf) {
      res.writeHead(403).end();
      return;
    }
    if (
      req.headers['content-type'] &&
      !/^application\/json(?:;|$)/i.test(req.headers['content-type'])
    ) {
      res.writeHead(415).end();
      return;
    }
    // Node does not automatically use chunked framing on DELETE. Forward the
    // validated byte length for the unchanged JSON stream, including account deletion.
    const length = req.headers['content-length'] ?? '0';
    if (req.headers['transfer-encoding'] || !/^\d+$/.test(length)) {
      res.writeHead(411).end();
      return;
    }
    if (Number(length) > 8192) {
      res.writeHead(413).end();
      return;
    }
    headers['content-length'] = length;
    headers['x-csrf-token'] = csrf;
    headers['content-type'] = 'application/json';
  }
  const upstream = request(
    apiOrigin + url.pathname + url.search,
    { method, headers, timeout: 15000 },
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
      if (privateCall && response.headers['set-cookie'])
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
  if (write) req.pipe(upstream);
  else upstream.end();
}
