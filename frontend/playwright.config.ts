import { defineConfig } from '@playwright/test';

export default defineConfig({
  testDir: './e2e',
  // Keep any failure context under the owner-only local state. Never publish browser artifacts.
  outputDir: '../tmp/p10/private/playwright-results',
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
    // The account journey switches both viewport and language mid-test to share one SQL fixture.
    {
      name: 'mobile',
      testIgnore: /account\.spec\.ts$/,
      use: { viewport: { width: 375, height: 812 } },
    },
  ],
});
