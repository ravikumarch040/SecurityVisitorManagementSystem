# Integrations roadmap (Phase 5)

Production integrations are large vendor-specific workstreams. This repository aligns interfaces in Application layer where present (`IAccessControlIntegration`, messaging hooks) and documents the intended adapters.

| Area | Target approach | Status |
|------|-----------------|--------|
| SSO (SAML / OIDC) | ASP.NET Core OpenIdConnect + per-tenant IdP metadata | Not implemented — configure IdP URLs + certificates per tenant |
| SMS | Twilio (or Vonage) via `IMessagingIntegration` | Not implemented |
| Chat | Slack/Teams incoming webhooks + signed callbacks | Partial — outbound webhooks exist for visit lifecycle |
| Calendar | Microsoft Graph + Google Calendar OAuth per host | Not implemented |
| ACS | Vendor adapter behind `IAccessControlIntegration` | Stub only |
| Badge / ZPL | Print agent + CUPS/IPP | Not implemented |
| ID scan | Kiosk SDK + `VisitDocument` evidence | Not implemented |

Secrets for each integration must be stored per-tenant in a vault or encrypted configuration; never committed.
