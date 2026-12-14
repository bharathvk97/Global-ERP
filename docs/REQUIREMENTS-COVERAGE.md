# Requirements coverage map

Mapped from *The core ERP requirements.docx* (Global Enterprise ERP master specification) plus the additional industries requested in the project brief.

| Spec area | Implementation |
|-----------|----------------|
| Multi-company / country / currency / language | `Organization`, `Company`, `Branch`, `Country`, `Currency`, `ExchangeRate`, `Language`, `TranslationEntry` |
| 3-layer industry config | `IndustryTemplate`, `CompanyIndustry`, `CompanyModuleActivation`, FormScope Global/Industry/Company |
| Dynamic UI / form builder | `FormDefinition`, `FieldDefinition`, `FieldOption`, `FormTab`, `FormSection`, `FieldValidationRule`, Form Builder UI |
| Hybrid storage | Core relational entities + `EntityExtensionValue` |
| Finance | GL/COA/journals/banks/payments/receipts/assets/mappings |
| Tax / GST / e-invoice / e-way | `TaxCode`, `TaxDocument`, `EWayBill`, `HsnSacCode` |
| HR & payroll | Employee, attendance, leave, payroll, claims, salary components |
| CRM | Customer, lead, campaign, interaction, complaint |
| Procurement | Supplier, PR, PO, GRN, supplier invoice |
| Inventory | Item, UOM, warehouse, stock balance/movement/count |
| WMS | Zones, locations, pallets, tasks, scan events |
| Packaging | Package definition/instance/content + QR |
| Production & costing | BOM, batch, consumption |
| Pricing & promotions | Price lists, promotions |
| Sales / POS | Sales order/invoice, POS sale |
| Security & audit | Users, roles, permissions, audit log, change history |
| Workflow | Definitions, steps, instances, actions |
| Notifications | Templates + messages in SQL; UI `/notifications`; API `/api/notifications` |
| AI / voice | Agent per module (seeded), recommendations, voice logs; panel on module screens; API `/api/ai` |
| User instructions | `UserInstructions` SQL table + UI `/instructions`; applied when AI agents run |
| Budget / performance | Budget plans/lines, targets, management alerts |
| Analytics | Reports, dashboards, KPIs |
| Industries 1–9 from doc | Automotive, Bakery, Footwear, Fresh food, Catering, Restaurant, Hotel, Laundry, Software/IT |
| Additional industries | Water, Ice cream, Packaging materials, Rice mill, Oil, Spices, Dental, Eye, Hospital, Salon/Spa |
| Web + mobile via shared API | `GlobalErp.Web` + `GlobalErp.Api` |
