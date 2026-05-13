# Design system (Phase 4)

**Decision (v1):** Use **Mantine** (`@mantine/core`, `@mantine/hooks`) for the admin/host surfaces for rapid accessibility-aware components and theming.

**Tenant branding:** theme tokens (primary/secondary) loaded from tenant settings API when available; fall back to default palette.

**OpenAPI client:** generate TypeScript types from the backend Swagger document:

```bash
cd src/Frontend/vms-frontend
npx openapi-typescript http://localhost:5000/swagger/v1/swagger.json -o src/api/schema.d.ts
```

(Replace URL with your running API; add the script to `package.json` when CI pins a swagger artifact.)

Kiosk bundle may stay on the same repo with route prefix `/kiosk/*` and a minimal runtime config for entry-point + language.
