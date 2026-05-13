# Documentation accuracy vs implementation

Use this file to avoid treating **aspirational** docs as **implemented**.

| Document | Status | Notes |
|----------|--------|-------|
| [architecture.md](architecture.md) | Mixed | Mentions AutoMapper; codebase uses manual DTOs / Mapster package unused in places — treat stack table as target, verify packages in `.csproj`. |
| [deployment.md](deployment.md) | Partial | Describes GitHub Actions; verify `.github/workflows/` exists per release. |
| [known-issues.md](known-issues.md) | Template | Many items reference Kubernetes/Prometheus not deployed in single-node Compose — see [v1-requirements-status.md](v1-requirements-status.md). |
| [index.md](index.md) | Updated | `project-overview.md` → use [requirements.md](requirements.md) + v1 status doc. |
| [design-system.md](design-system.md) | Planned | Mantine + OpenAPI codegen decision; UI rollout remains incremental. |
| [go-live-checklist.md](go-live-checklist.md) | Template | Phase 8 checklist — execute before production. |
| [integrations-roadmap.md](integrations-roadmap.md) | Roadmap | Phase 5 vendor integrations — interfaces/docs only until adapters land. |
| `infrastructure/docker-compose.prod.yml` | Partial | Postgres+Redis+API baseline; extend with nginx/monitoring per ops needs. |
| OpenAPI | Generated | Prefer `/swagger/v1/swagger.json` as source of truth over hand-written api-reference drift. |

**Rule**: If a feature is not listed **Built** or **Partial** with working paths in [v1-requirements-status.md](v1-requirements-status.md), assume it is not production-complete.
