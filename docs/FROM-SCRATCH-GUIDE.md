# Global ERP — from-scratch guide

This guide walks you from zero to a running multi-industry ERP based on *The core ERP requirements* document, with:

- Dynamic organization fields (Form Builder → SQL metadata + `EntityExtensionValue`)
- AI agents on every module (definitions + recommendations in SQL)
- Notifications stored in SQL Server
- User instructions stored in SQL Server and applied to AI agents

## 1. Prerequisites

1. Install [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
2. Install SQL Server or LocalDB (`Server=(localdb)\\MSSQLLocalDB`)
3. Clone / open this repo (`GlobalErp.sln`)

## 2. Configure SQL Server

Edit `src/GlobalErp.Web/appsettings.json` and `src/GlobalErp.Api/appsettings.json`:

```json
"Database": { "Provider": "SqlServer" },
"ConnectionStrings": {
  "ErpDatabase": "Server=(localdb)\\MSSQLLocalDB;Database=GlobalErp;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

Set admin password (optional):

```powershell
$env:SEED_ADMIN_PASSWORD = "ChangeMe!123"
```

## 3. Restore, migrate, run

```powershell
cd C:\Users\User\Documents\GlobalERP\GlobalErp
dotnet restore
dotnet build
dotnet run --project src\GlobalErp.Web
```

On first start the app:

1. Applies EF migrations to SQL Server
2. Seeds organizations, industries, COA, forms, workflows
3. Ensures one AI agent per module, notification templates, and sample user instructions

Open the URL shown in the console (typically `https://localhost:7xxx`). Sign in as `admin` with `SEED_ADMIN_PASSWORD` (or the password printed/configured in seed).

## 4. Organization-specific dynamic fields (how it works)

1. Open **Form Builder** (`/forms`)
2. Create a form for an entity (e.g. `CUSTOMER`, `ITEM`, `LEAD`)
3. Set **Scope**:
   - `Company` — only this organization/company
   - `Industry` — when that industry pack is active
   - `Global` — shared core
4. Add fields (text, number, dropdown, date, …)
5. Open **Dynamic Forms** (`/dynamic/CUSTOMER`) or module screens that use the renderer
6. Non-core field values persist in SQL table `EntityExtensionValues`

This matches the requirements’ 3-layer model: Global Core → Industry Template → Organization Customization.

## 5. User instructions (SQL)

1. Open **User Instructions** (`/instructions`)
2. Save title + content + module + type (`Operational`, `AIPrompt`, `Policy`, `SOP`)
3. Tick **Apply to AI agents**
4. Data is stored in `UserInstructions`

When you run a module AI agent, these rows are loaded and included in the recommendation text.

## 6. AI agents on all modules

1. Open **AI Agents** (`/ai-agents`) to see/register agents
2. On any module page (Finance, CRM, Inventory, …) use the **AI agent** panel → **Run AI**
3. Results store in `AiRecommendations`
4. An in-app row is written to `NotificationMessages`

## 7. Notifications (SQL)

1. Open **Notifications** (`/notifications`)
2. Send a message or let AI create one
3. Mark read — `IsRead` / `ReadAtUtc` update in SQL
4. Templates live in `NotificationTemplates`

## 8. Module map (UI routes)

| Area | Route |
|------|--------|
| Form Builder | `/forms` |
| User instructions | `/instructions` |
| Notifications | `/notifications` |
| AI agents | `/ai-agents` |
| CRM customers / leads | `/customers`, `/leads` |
| Finance / Tax | `/finance`, `/tax` |
| HR | `/employees` |
| Inventory / warehouses / WMS | `/items`, `/warehouses`, `/wms` |
| Procurement / Sales | `/procurement`, `/sales` |
| Production / Pricing | `/production`, `/pricing` |
| Workflow / Budget / Analytics | `/workflow`, `/budget`, `/analytics` |
| Industry packs | `/industries` |

## 9. API (mobile / integrations)

Run `dotnet run --project src\GlobalErp.Api` and call (JWT from `/api/auth/login`):

- `GET /api/modules/dashboard`
- `GET/POST /api/modules/customers`, `items`, `leads`, …
- `GET/POST /api/ai/agents`, `POST /api/ai/run`
- `GET/POST /api/ai/instructions`
- `GET/POST /api/notifications`, `POST /api/notifications/send`
- `GET/POST /api/forms/...` (form metadata)

## 10. What “full ERP” means in this codebase

- **Domain models** for all core modules from the master spec (finance, tax, HR, CRM, procurement, inventory, WMS, packaging, production, pricing, sales, workflow, notifications, AI, budget, analytics, industry ops)
- **SQL persistence** via EF Core (`ErpDbContext`)
- **Runtime UI configuration** via Form Builder (no redeploy for new org fields)
- **Working Blazor screens + APIs** for the modules listed above
- Industry packs seeded for the 19 industries in the brief

Deep industry workflows (hotel PMS folio posting, van-driver settlement math, dental charting UI, etc.) continue as iterative builds on the same domain + form + AI + notification platform.

## 11. Suggested next build order

1. Document entry screens that write full transactional headers/lines (SO, PO, journal)
2. Workflow engine execution UI (approve/reject instances)
3. Wire external LLM provider behind `IAiAgentService` while keeping SQL audit trail
4. Mobile client against `GlobalErp.Api`
5. Industry-by-industry dynamic forms + dashboards
