/**
 * localStorage serializes undefined as the string "undefined". That value is truthy,
 * gets sent as Authorization: Bearer undefined, and ASP.NET rejects it with 401 —
 * triggering the SPA's hard redirect loop back to login.
 */
export function sanitizeStoredAccessToken(raw: string | null): string | null {
  if (raw === null || raw === undefined) return null;
  const t = typeof raw === 'string' ? raw.trim() : String(raw).trim();
  if (!t || t === 'undefined' || t === 'null') return null;
  return t;
}

/** Accept camelCase or PascalCase from JSON (some proxies / serializers differ). */
export function parseTokensFromAuthPayload(data: unknown): { accessToken: string; refreshToken: string } {
  const d = data as Record<string, unknown>;
  const rawAccess =
    typeof d.accessToken === 'string'
      ? d.accessToken
      : typeof d.AccessToken === 'string'
        ? String(d.AccessToken)
        : '';
  const rawRefresh =
    typeof d.refreshToken === 'string'
      ? d.refreshToken
      : typeof d.RefreshToken === 'string'
        ? String(d.RefreshToken)
        : '';
  return {
    accessToken: sanitizeStoredAccessToken(rawAccess) ?? '',
    refreshToken: sanitizeStoredAccessToken(rawRefresh) ?? '',
  };
}
