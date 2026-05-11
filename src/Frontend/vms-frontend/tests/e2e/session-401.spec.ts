import { expect, test } from '@playwright/test';

test.describe('Session handling', () => {
  test('clears session and redirects to login on 401', async ({ page }) => {
    await page.addInitScript(() => {
      localStorage.setItem('accessToken', 'expired-token');
      localStorage.setItem('refreshToken', 'refresh-token');
      localStorage.setItem(
        'user',
        JSON.stringify({
          userId: 'u1',
          email: 'admin@vms.local',
          fullName: 'Admin',
          roles: ['TenantAdmin'],
        })
      );
    });

    await page.route('**/api/locations', async (route) => {
      await route.fulfill({
        status: 401,
        contentType: 'application/json',
        body: JSON.stringify({ error: 'Unauthorized' }),
      });
    });

    await page.goto('/');
    await expect(page).toHaveURL(/\/login$/);
    await expect(page.getByTestId('login-page')).toBeVisible();

    await expect(page.getByTestId('login-form')).toBeVisible();
  });
});
