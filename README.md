# Global Enterprise ERP

Metadata-driven, multi-industry ASP.NET Core ERP platform based on the *Global Enterprise ERP* master requirements specification.

## What you get

- **Hybrid data model**: relational tables for core ERP entities + `EntityExtensionValue` for company/industry-configurable fields
- **Dynamic Form Builder**: create/edit/hide fields, tabs, sections, dropdowns, dependent dropdowns, validations, visibility rules, reorder — **no redeploy**
- **Shared API** (`GlobalErp.Api`) for web and mobile clients
- **Blazor Server admin UI** (`GlobalErp.Web`) with form designer and module screens
- **19 industry templates** (9 from the requirements doc + water, ice cream, packaging, rice mill, oil, spices, dental, eye, hospital, salon/spa)
- **EF Core migrations** for SQLite (default) or SQL Server

### Core modules (from the specification)

Organization, Finance & Accounting, Tax/GST/e-Invoice/E-Way Bill, HR & Payroll, CRM, Procurement, Inventory, WMS, Packaging, Production & Costing, Pricing & Promotions, Sales/POS, Workflow & Approvals, Security & Audit, Notifications, AI agents, Analytics, Budget/Targets/Alerts, Industry operations.

## Solution layout

```
GlobalErp.sln
src/
  GlobalErp.Domain/           # Entities & enums
  GlobalErp.Application/      # DTOs & service contracts
  GlobalErp.Infrastructure/   # EF Core, migrations, seed, services
  GlobalErp.Api/              # REST API + Swagger
  GlobalErp.Web/              # Blazor Server UI + same APIs
```

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- (Optional) SQL Server if you switch the provider

## Step-by-step: run locally

### 1. Restore and build

```bash
cd <repo-root>
dotnet restore
dotnet build
```

### 2. Apply migrations (optional — apps also migrate on startup)

```bash
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef database update \
  --project src/GlobalErp.Infrastructure \
  --startup-project src/GlobalErp.Api
```

### 3. Set the initial admin password

```bash
export SEED_ADMIN_PASSWORD='choose-a-strong-password'
```

Required on first database seed. JWT signing keys are generated at runtime and stored in the database.

### 4. Run the Web UI (recommended first)

```bash
dotnet run --project src/GlobalErp.Web --urls http://127.0.0.1:5299
```

Open `http://127.0.0.1:5299`

**Login:** user `admin` with the password from `SEED_ADMIN_PASSWORD` (set before first run)

### 5. Run the API (for mobile / integrations)

```bash
dotnet run --project src/GlobalErp.Api --urls http://127.0.0.1:5188
```

Swagger: `http://127.0.0.1:5188/swagger`

### Useful API examples

```bash
# Login
curl -s -X POST http://127.0.0.1:5188/api/auth/login \
  -H "Content-Type: application/json" \
  -d "{\"userName\":\"admin\",\"password\":\"$SEED_ADMIN_PASSWORD\"}"

# List forms (replace org/company ids from login response / seed)
curl "http://127.0.0.1:5188/api/forms?organizationId=<ORG_ID>&companyId=<COMPANY_ID>"
```

## Switch to SQL Server

In `appsettings.json` of Api or Web:

```json
{
  "Database": { "Provider": "SqlServer" },
  "ConnectionStrings": {
    "ErpDatabase": "Server=localhost;Database=GlobalErp;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

Then recreate the migration provider if needed:

```bash
dotnet ef migrations add InitialSqlServer \
  --project src/GlobalErp.Infrastructure \
  --startup-project src/GlobalErp.Api
dotnet ef database update \
  --project src/GlobalErp.Infrastructure \
  --startup-project src/GlobalErp.Api
```

## Dynamic Form Builder — how it works

1. Open **Form Builder** in the web app
2. Create a form or open a seeded one (e.g. `CUSTOMER`, `GARAGE_JOB_CARD`, `HOSPITAL_ADMISSION`)
3. Add fields (all supported types: text, number, dropdown, lookup, barcode, calculated, …)
4. Reorder with Up/Down; hide fields without deleting historical data
5. Open **Dynamic Forms** to render the form from metadata at runtime
6. Extension field values are stored in `EntityExtensionValues` while core columns stay on relational tables

## Seeded demo data

- Organization `GLOBAL` / company `DEMO`
- Countries, currencies, languages from the specification
- Chart of accounts, tax code, warehouse, sample items
- Industry templates for all supported industries
- Core + industry forms and a sample PO approval workflow

## Mobile clients

Use `GlobalErp.Api` with JWT from `/api/auth/login`. The same form metadata endpoints power mobile UIs so web and mobile stay aligned.

## Notes

- This repository delivers a **complete platform foundation**: domain model, migrations, metadata engine, APIs, admin UI, industry packs and seed data matching the requirements document.
- Industry-specific operational depth (e.g. full 3,000-bed HIS workflows, ZATCA XML signing, WhatsApp connectors) is modeled and extensible via metadata/industry templates; wire external providers through the API-first integration layer as credentials become available.
