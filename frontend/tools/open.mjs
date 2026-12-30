import { mkdirSync } from 'node:fs';
import { spawn } from 'node:child_process';
import { join } from 'node:path';
import { firefox } from 'playwright';
import { prepareBrowser, state, site } from './browser.mjs';
prepareBrowser();
const profile = process.argv[2] === 'second' ? 'second-profile' : 'profile';
mkdirSync(join(state, profile), { recursive: true });
const child = spawn(
  firefox.executablePath(),
  ['-no-remote', '-profile', join(state, profile), site],
  { detached: true, stdio: 'ignore' },
);
child.unref();
