import { test, expect } from '@playwright/test';

test.describe('Smoke Tests - User Flow', () => {

  test('首页可访问并显示欢迎标题', async ({ page }) => {
    await page.goto('/');
    await expect(page.locator('h1')).toHaveText(/欢迎使用座位预约系统/);
    await expect(page.locator('a.navbar-brand')).toBeVisible();
  });

  test('座位列表页显示9个座位', async ({ page }) => {
    await page.goto('/Seats');
    await expect(page.locator('h1')).toHaveText('座位列表');
    const cards = page.locator('.card');
    await expect(cards).toHaveCount(9);
  });

  test('切换用户到张三并查看我的预约', async ({ page }) => {
    await page.goto('/');
    await page.selectOption('select[name="userId"]', '1');
    await page.click('button:has-text("切换")');
    await page.waitForURL('**/');
    await page.goto('/Bookings/MyBookings');
    await expect(page.locator('h1')).toHaveText('我的预约');
    await expect(page.locator('strong').first()).toContainText('张三');
  });
});

test.describe('Smoke Tests - Admin Flow', () => {

  test('管理员登录页可访问', async ({ page }) => {
    await page.goto('/Admin/Login');
    await expect(page.locator('h2')).toHaveText('管理员登录');
  });

  test('管理员登录成功跳转预约管理', async ({ page }) => {
    await page.goto('/Admin/Login');
    await page.fill('input[name="Username"]', 'admin');
    await page.fill('input[name="Password"]', '123456');
    await page.click('button[type="submit"]');
    await page.waitForURL('**/Admin/Bookings');
    await expect(page.locator('h1')).toHaveText('预约管理');
  });

  test('未登录访问管理页被拦截到登录页', async ({ page }) => {
    await page.goto('/Admin/Bookings');
    await expect(page.locator('h2')).toHaveText('管理员登录');
  });
});

test.describe('Smoke Tests - Critical Rules', () => {

  test('进入座位详情页', async ({ page }) => {
    await page.goto('/Seats');
    const detailLink = page.locator('a:has-text("查看详情")').first();
    await expect(detailLink).toBeVisible();
    await detailLink.click();
    await page.waitForURL('**/Seats/Detail/**');
    await expect(page.locator('h1')).toBeVisible();
  });
});
