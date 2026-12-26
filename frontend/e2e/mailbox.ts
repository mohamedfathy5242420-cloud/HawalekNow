import { readFileSync } from 'node:fs';
import { resolve } from 'node:path';
import { setTimeout as delay } from 'node:timers/promises';

interface Letter {
  ID: string;
  To: { Address: string }[];
}
export class Mailbox {
  private seen = new Set<string>();
  private origin = readFileSync(resolve('../tmp/p10/private/mailpit-url'), 'utf8').trim();
  private readonly email: string;
  constructor(email: string) {
    this.email = email;
    if (
      !/^http:\/\/127\.0\.0\.1:\d+$/.test(this.origin) ||
      !/^p11[0-9a-f]{32}@example\.test$/.test(email)
    )
      throw Error('Expected an isolated mailbox');
  }
  private async read(path: string) {
    const response = await fetch(this.origin + '/api/v1/' + path, {
      redirect: 'error',
      signal: AbortSignal.timeout(5000),
    });
    if (!response.ok) throw Error('Mailpit unavailable');
    return response.json();
  }
  async next(purpose = 'EmailConfirmation') {
    const deadline = Date.now() + 150000;
    while (Date.now() < deadline) {
      const data = await this.read('search?query=' + encodeURIComponent('to:' + this.email));
      for (const message of data.messages as Letter[]) {
        if (this.seen.has(message.ID) || !message.To.some((t) => t.Address === this.email))
          continue;
        this.seen.add(message.ID);
        const detail = await this.read('message/' + encodeURIComponent(message.ID));
        if (!detail.Text.includes('Purpose: ' + purpose)) continue;
        const code = detail.Text.match(/Code: (\d{6})\b/)?.[1];
        if (code) return code as string;
      }
      await delay(2000);
    }
    throw Error('Expected a new test email within 150 seconds');
  }
}
