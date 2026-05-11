import { expect, test } from '@playwright/test';

test.describe('Login and register', () => {
  test('submits login and lands on dashboard', async ({ page }) => {
    await page.route('**/api/auth/login', async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify({
          accessToken: 'fake-access-token',
          refreshToken: 'fake-refresh-token',
          userId: 'user-1',
          email: 'admin@vms.local',
          fullName: 'Admin User',
          roles: ['TenantAdmin'],
        }),
      });
    });

    await page.goto('/login');
    await page.getByTestId('login-email').fill('admin@vms.local');
    await page.getByTestId('login-password').fill('Admin@123!');
    await page.getByTestId('login-submit').click();

    await expect(page).toHaveURL('/');
    await expect(page.getByTestId('dashboard-page')).toBeVisible();
    await expect(page.getByTestId('admin-layout')).toBeVisible();
  });

  test('submits register and lands on dashboard', async ({ page }) => {
    await page.route('**/api/auth/register', async (route) => {
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify({
          accessToken: 'new-access-token',
          refreshToken: 'new-refresh-token',
          userId: 'user-2',
          email: 'owner@example.com',
          fullName: 'Owner User',
          roles: ['TenantAdmin'],
        }),
      });
    });

    await page.goto('/register');
    await page.getByTestId('register-first-name').fill('Owner');
    await page.getByTestId('register-last-name').fill('User');
    await page.getByTestId('register-tenant-name').fill('Acme Security');
    await page.getByTestId('register-email').fill('owner@example.com');
    await page.getByTestId('register-password').fill('Register@123!');
    await page.getByTestId('register-submit').click();

    await expect(page).toHaveURL('/');
    await expect(page.getByTestId('dashboard-page')).toBeVisible();
  });
});
