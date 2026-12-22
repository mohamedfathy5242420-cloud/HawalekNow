import { defineConfig } from '@playwright/test';

export default defineConfig({
  testDir: './e2e',
  globalSetup: './tools/setup-browser.mjs',
  workers: 1,
  timeout: 90000,
  expect: { timeout: 20000 },
  use: {
    browserName: 'firefox',
    baseURL: 'https://127.0.0.1:4443',
    trace: 'off',
    video: 'off',
    screenshot: 'off',
  },
  projects: [
    { name: 'desktop', use: { viewport: { width: 1366, height: 860 } } },
    { name: 'mobile', use: { viewport: { width: 375, height: 812 } } },
  ],
});
