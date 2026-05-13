# Go-live checklist (Phase 8)

Use this before production approval. Items reference code/docs in-repo and external activities.

## Security

- [ ] Penetration test (OWASP ASVS L2) scheduled / report stored.
- [ ] Secrets only via env / secret manager (no committed JWT/QR/SMTP passwords).
- [ ] Hangfire dashboard credentials set (`Hangfire:Dashboard:*`) and Swagger disabled in Production.
- [ ] TLS termination documented (nginx / reverse proxy) with HSTS where applicable.

## Operations

- [ ] `infrastructure/docker-compose.prod.yml` or equivalent reviewed for your host.
- [ ] Database backups + restore drill documented (RPO/RTO vs `docs/requirements.md`).
- [ ] CI green: `.github/workflows/ci.yml` + optional `cd.yml` publish path tested on a staging tag.

## Product / QA

- [ ] Load / performance test vs NFRs (`docs/nfr-performance.md` targets).
- [ ] Accessibility spot-check (WCAG 2.1 AA) on admin + visitor + kiosk surfaces when built.

## Sign-off

- [ ] Product owner sign-off.
- [ ] Security/IT sign-off.
- [ ] Operations runbook owner sign-off.
