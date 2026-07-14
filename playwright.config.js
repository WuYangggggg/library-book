import { defineConfig } from '@playwright/test';

export default defineConfig({
  testDir: './e2e',
  timeout: 30000,
  fullyParallel: false,
  retries: 0,
  use: {
    baseURL: 'http://localhost:5126',
    channel: 'msedge',
    headless: true,
    viewport: { width: 1280, height: 720 },
    actionTimeout: 10000,
  },
  webServer: {
    command: 'dotnet run --project src/SeatBooking/SeatBooking.Web/SeatBooking.Web.csproj',
    url: 'http://localhost:5126',
    reuseExistingServer: false,
    timeout: 60000,
  },
});
