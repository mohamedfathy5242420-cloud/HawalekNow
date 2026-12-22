import { readFileSync } from 'node:fs';
import { get } from 'node:https';
import { setTimeout as pause } from 'node:timers/promises';

const url = process.argv[2];
const ca = readFileSync(process.env.P10_STATE + '/ca.pem');
for (let attempt = 0; attempt < 90; attempt++) {
  const ready = await new Promise((resolve) => {
    get(url, { ca, timeout: 20000 }, (response) => {
      let data = '';
      response.setEncoding('utf8');
      response.on('data', (chunk) => (data += chunk));
      response.on('end', () =>
        resolve(
          response.statusCode === 200 &&
            (url.includes('/api/') ? data.includes('"items":[') : data.includes('<app-root')),
        ),
      );
    })
      .on('timeout', function () {
        this.destroy();
      })
      .on('error', () => resolve(false));
  });
  if (ready) {
    console.log('HTTPS OK', url);
    process.exit(0);
  }
  await pause(1000);
}
throw new Error('Check P10 process logs and certificate validity');
