using GlobalErp.Domain.Ai;
using GlobalErp.Domain.Enums;
using GlobalErp.Domain.Finance;
using GlobalErp.Domain.Inventory;
using GlobalErp.Domain.Metadata;
using GlobalErp.Domain.Notifications;
using GlobalErp.Domain.Organization;
using GlobalErp.Domain.Security;
using GlobalErp.Domain.Workflow;
using GlobalErp.Infrastructure.Identity;
using GlobalErp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace GlobalErp.Infrastructure.Seeding;

public class ErpDbSeeder
{
    private readonly ErpDbContext _db;
    private readonly ILogger<ErpDbSeeder> _logger;

    public ErpDbSeeder(ErpDbContext db, ILogger<ErpDbSeeder> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        await _db.Database.MigrateAsync(ct);

        if (!await _db.Organizations.AnyAsync(ct))
        {
            _logger.LogInformation("Seeding Global ERP foundation data...");

            SeedCountries();
            SeedCurrencies();
            SeedLanguages();
            SeedModules();
            var industries = SeedIndustryTemplates();
            var org = SeedOrganization();
            var company = SeedDemoCompany(org, industries);
            SeedChartOfAccounts(org.Id, company.Id);
            SeedWarehouseAndItems(org.Id, company.Id);
            SeedAdminUser(org, company);
            SeedNumberSequences(org.Id, company.Id);
            SeedCoreForms(org.Id, company.Id);
            SeedIndustryForms(org.Id, company.Id);
            SeedSampleWorkflow(org.Id, company.Id);

            await _db.SaveChangesAsync(ct);
            _logger.LogInformation("Seed completed. Sign in with user 'admin' using SEED_ADMIN_PASSWORD.");
        }
        else
        {
            _logger.LogInformation("Database already seeded.");
        }

        await EnsureAdminPasswordAsync(ct);
        await EnsurePlatformServicesAsync(ct);
    }

    /// <summary>
    /// Keeps the seeded admin password aligned with SEED_ADMIN_PASSWORD (or Admin@LocalDev1 in Development).
    /// </summary>
    private async Task EnsureAdminPasswordAsync(CancellationToken ct)
    {
        var desired = Environment.GetEnvironmentVariable("SEED_ADMIN_PASSWORD");
        if (string.IsNullOrWhiteSpace(desired))
            desired = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") is "Development" or null
                ? "Admin@LocalDev1"
                : null;
        if (string.IsNullOrWhiteSpace(desired)) return;

        var admin = await _db.Users.FirstOrDefaultAsync(x => x.UserName == "admin", ct);
        if (admin is null) return;

        if (!PasswordHasher.Verify(desired, admin.PasswordHash))
        {
            admin.PasswordHash = PasswordHasher.Hash(desired);
            admin.IsActive = true;
            await _db.SaveChangesAsync(ct);
            _logger.LogInformation("Admin password synchronized from SEED_ADMIN_PASSWORD / Development default.");
        }
    }

    /// <summary>
    /// Idempotent seed for AI agents, notification templates, and starter user instructions.
    /// </summary>
    private async Task EnsurePlatformServicesAsync(CancellationToken ct)
    {
        var org = await _db.Organizations.AsNoTracking().OrderBy(x => x.CreatedAtUtc).FirstOrDefaultAsync(ct);
        var company = await _db.Companies.AsNoTracking().OrderBy(x => x.CreatedAtUtc).FirstOrDefaultAsync(ct);
        if (org is null || company is null) return;

        if (!await _db.AiAgentDefinitions.AnyAsync(x => x.OrganizationId == org.Id, ct))
        {
            foreach (ModuleCode module in Enum.GetValues(typeof(ModuleCode)))
            {
                _db.AiAgentDefinitions.Add(new AiAgentDefinition
                {
                    OrganizationId = org.Id,
                    CompanyId = company.Id,
                    Code = $"AI-{module}",
                    Name = $"{module} Agent",
                    Purpose = "Recommendation",
                    ModuleScope = module.ToString(),
                    RequiresHumanApproval = true,
                    IsActive = true,
                    ConfigurationJson = $"{{\"module\":\"{module}\",\"usesUserInstructions\":true}}"
                });
            }
            _db.AiAgentDefinitions.Add(new AiAgentDefinition
            {
                OrganizationId = org.Id,
                CompanyId = company.Id,
                Code = "AI-PLATFORM",
                Name = "Platform Orchestrator",
                Purpose = "Automation",
                ModuleScope = "All",
                RequiresHumanApproval = true,
                IsActive = true
            });
        }

        if (!await _db.NotificationTemplates.AnyAsync(x => x.OrganizationId == org.Id, ct))
        {
            _db.NotificationTemplates.AddRange(
                new NotificationTemplate
                {
                    OrganizationId = org.Id, CompanyId = company.Id, Code = "AI_RECOMMENDATION",
                    Name = "AI recommendation", Channel = NotificationChannel.InApp,
                    SubjectTemplate = "AI recommendation ready", BodyTemplate = "{{details}}", LanguageCode = "en"
                },
                new NotificationTemplate
                {
                    OrganizationId = org.Id, CompanyId = company.Id, Code = "APPROVAL_PENDING",
                    Name = "Approval pending", Channel = NotificationChannel.InApp,
                    SubjectTemplate = "Approval required", BodyTemplate = "{{document}} awaits your approval.", LanguageCode = "en"
                },
                new NotificationTemplate
                {
                    OrganizationId = org.Id, CompanyId = company.Id, Code = "STOCK_LOW",
                    Name = "Low stock alert", Channel = NotificationChannel.InApp,
                    SubjectTemplate = "Low stock", BodyTemplate = "Item {{item}} is below reorder level.", LanguageCode = "en"
                });
        }

        if (!await _db.UserInstructions.AnyAsync(x => x.OrganizationId == org.Id, ct))
        {
            _db.UserInstructions.AddRange(
                new UserInstruction
                {
                    OrganizationId = org.Id, CompanyId = company.Id, Module = ModuleCode.CRM,
                    InstructionType = "AIPrompt", Title = "CRM follow-up policy",
                    Content = "Prioritize leads older than 3 days without contact. Never recommend auto-discount above 10% without approval.",
                    Priority = 100, ApplyToAiAgents = true
                },
                new UserInstruction
                {
                    OrganizationId = org.Id, CompanyId = company.Id, Module = ModuleCode.Inventory,
                    InstructionType = "Policy", Title = "Stock reorder rule",
                    Content = "Suggest purchase requisitions when on-hand falls below reorder level. Prefer FEFO for expiry-tracked items.",
                    Priority = 90, ApplyToAiAgents = true
                },
                new UserInstruction
                {
                    OrganizationId = org.Id, CompanyId = company.Id, Module = ModuleCode.Finance,
                    InstructionType = "SOP", Title = "Period close checklist",
                    Content = "Before period close: post all journals, reconcile bank, clear suspense, and confirm tax documents.",
                    Priority = 80, ApplyToAiAgents = true
                });
        }

        await _db.SaveChangesAsync(ct);
        _logger.LogInformation("Platform AI/notifications/instructions ensured.");
    }

    private void SeedCountries()
    {
        var countries = new (string Code, string Name, string Currency, bool Rtl, string Tax, bool EInv)[]
        {
            ("AE","United Arab Emirates","AED",true,"VAT",true),
            ("SA","Saudi Arabia","SAR",true,"VAT",true),
            ("QA","Qatar","QAR",true,"VAT",false),
            ("OM","Oman","OMR",true,"VAT",false),
            ("KW","Kuwait","KWD",true,"VAT",false),
            ("BH","Bahrain","BHD",true,"VAT",false),
            ("IN","India","INR",false,"GST",true),
            ("LK","Sri Lanka","LKR",false,"VAT",false),
            ("BD","Bangladesh","BDT",false,"VAT",false),
            ("MY","Malaysia","MYR",false,"SST",true),
            ("VN","Vietnam","VND",false,"VAT",false),
            ("TH","Thailand","THB",false,"VAT",false),
            ("KH","Cambodia","KHR",false,"VAT",false),
            ("BJ","Benin","XOF",false,"VAT",false),
            ("CI","Ivory Coast","XOF",false,"VAT",false),
            ("CA","Canada","CAD",false,"SalesTax",false),
            ("AU","Australia","AUD",false,"GST",false),
            ("GB","United Kingdom","GBP",false,"VAT",false),
            ("US","United States","USD",false,"SalesTax",false)
        };
        foreach (var c in countries)
        {
            _db.Countries.Add(new Country
            {
                Code = c.Code, Name = c.Name, CurrencyCode = c.Currency,
                IsRtl = c.Rtl, TaxSystem = c.Tax, SupportsEInvoicing = c.EInv
            });
        }
    }

    private void SeedCurrencies()
    {
        foreach (var (code, name, symbol) in new[]
        {
            ("AED","UAE Dirham","د.إ"),("SAR","Saudi Riyal","﷼"),("USD","US Dollar","$"),
            ("INR","Indian Rupee","₹"),("EUR","Euro","€"),("GBP","British Pound","£"),
            ("MYR","Malaysian Ringgit","RM"),("QAR","Qatari Riyal","﷼")
        })
        {
            _db.Currencies.Add(new Currency { Code = code, Name = name, Symbol = symbol });
        }
    }

    private void SeedLanguages()
    {
        foreach (var (code, name, rtl) in new[]
        {
            ("en","English",false),("ar","Arabic",true),("hi","Hindi",false),
            ("ml","Malayalam",false),("ta","Tamil",false),("fr","French",false),
            ("vi","Vietnamese",false),("th","Thai",false),("km","Khmer",false),("bn","Bengali",false)
        })
        {
            _db.Languages.Add(new Language { Code = code, Name = name, IsRtl = rtl });
        }
    }

    private void SeedModules()
    {
        foreach (ModuleCode code in Enum.GetValues(typeof(ModuleCode)))
        {
            _db.ModuleDefinitions.Add(new ModuleDefinition
            {
                Code = code,
                Name = code.ToString(),
                IsCore = code is not ModuleCode.IndustryOps and not ModuleCode.AI,
                Description = $"{code} module from Global ERP specification"
            });
        }
    }

    private List<IndustryTemplate> SeedIndustryTemplates()
    {
        var defs = new (IndustryCode Code, string Name, string Desc)[]
        {
            (IndustryCode.AutomotiveTyreGarage, "Automotive Tyre Trading & Garage", "Tyre trading, auto care, garage job cards, VIN tracking"),
            (IndustryCode.Bakery, "Bakery Manufacturing & Van Sales", "Bakery production, retail, distribution and van sales"),
            (IndustryCode.Footwear, "Footwear Manufacturing & Distribution", "Footwear manufacturing, trading and distribution"),
            (IndustryCode.FreshFood, "Fresh Food Manufacturing & Van Sales", "Fresh food production, trading and van sales"),
            (IndustryCode.Catering, "Catering Services", "Event and institutional catering operations"),
            (IndustryCode.Restaurant, "Restaurant / QSR / Delivery", "POS, online ordering and delivery"),
            (IndustryCode.Hotel, "Hotel & Hospitality", "Premium hotel PMS, rooms, folios and F&B"),
            (IndustryCode.Laundry, "Laundry & Dry Cleaning", "Pickup/delivery laundry management"),
            (IndustryCode.SoftwareIT, "Software / IT Services", "Projects, AMC, timesheets and billing"),
            (IndustryCode.WaterManufacturing, "Water Manufacturing & Distribution", "Bottled water production and distribution"),
            (IndustryCode.IceCream, "Ice Cream Manufacturing & Distribution", "Cold-chain ice cream manufacturing and distribution"),
            (IndustryCode.PackagingMaterials, "Packaging Materials", "Packaging and packaging-material manufacturing"),
            (IndustryCode.RiceMill, "Rice Mill & Distribution", "Rice milling, grading and distribution"),
            (IndustryCode.OilManufacturing, "Oil Manufacturing & Distribution", "Edible oil manufacturing and distribution"),
            (IndustryCode.SpicesMasala, "Spices & Masala Manufacturing", "Spice blending, packing and distribution"),
            (IndustryCode.DentalClinic, "Dental Clinics", "Dental patient care, charting and billing"),
            (IndustryCode.EyeClinic, "Eye Clinics", "Ophthalmology / optometry clinic operations"),
            (IndustryCode.MultiSpecialityHospital, "Multi-Speciality Hospital (~3000 beds)", "Large hospital clinical and administrative operations"),
            (IndustryCode.SalonSpa, "Salons & Spas", "Appointment, membership and retail spa operations")
        };

        var list = new List<IndustryTemplate>();
        foreach (var d in defs)
        {
            var t = new IndustryTemplate
            {
                Code = d.Code,
                Name = d.Name,
                Description = d.Desc,
                ModuleActivationsJson = "[\"Finance\",\"HR\",\"CRM\",\"Procurement\",\"Inventory\",\"Sales\",\"Budget\",\"Workflow\"]",
                Version = 1,
                IsActive = true
            };
            list.Add(t);
            _db.IndustryTemplates.Add(t);
        }
        return list;
    }

    private Organization SeedOrganization()
    {
        var org = new Organization
        {
            Code = "GLOBAL",
            Name = "Global Enterprise Group",
            LegalName = "Global Enterprise Holdings",
            DefaultLanguage = "en",
            ReportingCurrency = "USD"
        };
        _db.Organizations.Add(org);
        return org;
    }

    private Company SeedDemoCompany(Organization org, List<IndustryTemplate> industries)
    {
        var company = new Company
        {
            OrganizationId = org.Id,
            Code = "DEMO",
            Name = "Demo Trading & Manufacturing LLC",
            LegalName = "Demo Trading & Manufacturing LLC",
            CountryCode = "AE",
            FunctionalCurrency = "AED",
            TaxRegistrationNumber = "100000000000003",
            PrimaryIndustry = IndustryCode.Bakery,
            BusinessStructure = "Mainland"
        };
        _db.Companies.Add(company);

        _db.Branches.AddRange(
            new Branch { OrganizationId = org.Id, CompanyId = company.Id, Code = "HQ", Name = "Head Office", BranchType = "Office", City = "Dubai", CountryCode = "AE" },
            new Branch { OrganizationId = org.Id, CompanyId = company.Id, Code = "FAC1", Name = "Main Factory", BranchType = "Factory", City = "Dubai", CountryCode = "AE" },
            new Branch { OrganizationId = org.Id, CompanyId = company.Id, Code = "WH1", Name = "Central Warehouse", BranchType = "Warehouse", City = "Dubai", CountryCode = "AE" },
            new Branch { OrganizationId = org.Id, CompanyId = company.Id, Code = "SH1", Name = "Retail Outlet", BranchType = "Shop", City = "Dubai", CountryCode = "AE" }
        );

        _db.Departments.AddRange(
            new Department { OrganizationId = org.Id, CompanyId = company.Id, Code = "FIN", Name = "Finance" },
            new Department { OrganizationId = org.Id, CompanyId = company.Id, Code = "HR", Name = "Human Resources" },
            new Department { OrganizationId = org.Id, CompanyId = company.Id, Code = "OPS", Name = "Operations" },
            new Department { OrganizationId = org.Id, CompanyId = company.Id, Code = "SALES", Name = "Sales" }
        );

        foreach (var ind in industries)
        {
            _db.CompanyIndustries.Add(new CompanyIndustry
            {
                OrganizationId = org.Id,
                CompanyId = company.Id,
                IndustryCode = ind.Code,
                IndustryTemplateId = ind.Id,
                IsPrimary = ind.Code == IndustryCode.Bakery
            });
        }

        foreach (ModuleCode code in Enum.GetValues(typeof(ModuleCode)))
        {
            _db.CompanyModuleActivations.Add(new CompanyModuleActivation
            {
                OrganizationId = org.Id,
                CompanyId = company.Id,
                ModuleCode = code,
                IsEnabled = true
            });
        }

        return company;
    }

    private void SeedChartOfAccounts(Guid orgId, Guid companyId)
    {
        var accounts = new (string Code, string Name, AccountType Type)[]
        {
            ("1000","Assets",AccountType.Asset),
            ("1100","Cash and Bank",AccountType.Asset),
            ("1200","Accounts Receivable",AccountType.Asset),
            ("1300","Inventory",AccountType.Asset),
            ("1400","Fixed Assets",AccountType.Asset),
            ("2000","Liabilities",AccountType.Liability),
            ("2100","Accounts Payable",AccountType.Liability),
            ("2200","Tax Payable",AccountType.Liability),
            ("3000","Equity",AccountType.Equity),
            ("4000","Revenue",AccountType.Revenue),
            ("4100","Sales Revenue",AccountType.Revenue),
            ("5000","Expenses",AccountType.Expense),
            ("5100","Cost of Goods Sold",AccountType.Expense),
            ("5200","Payroll Expense",AccountType.Expense),
            ("5300","Operating Expenses",AccountType.Expense)
        };
        foreach (var a in accounts)
        {
            _db.ChartOfAccounts.Add(new ChartOfAccount
            {
                OrganizationId = orgId,
                CompanyId = companyId,
                AccountCode = a.Code,
                AccountName = a.Name,
                AccountType = a.Type,
                IsPostingAccount = a.Code is not ("1000" or "2000" or "3000" or "4000" or "5000")
            });
        }

        _db.TaxCodes.Add(new Domain.Tax.TaxCode
        {
            OrganizationId = orgId,
            CompanyId = companyId,
            Code = "VAT5",
            Name = "UAE VAT 5%",
            CountryCode = "AE",
            TaxType = "VAT",
            Rate = 5,
            EffectiveFrom = new DateTime(2018, 1, 1)
        });
    }

    private void SeedWarehouseAndItems(Guid orgId, Guid companyId)
    {
        var wh = new Warehouse
        {
            OrganizationId = orgId,
            CompanyId = companyId,
            Code = "WH-MAIN",
            Name = "Main Warehouse",
            AdvancedWmsEnabled = true
        };
        _db.Warehouses.Add(wh);

        _db.Items.AddRange(
            new Item { OrganizationId = orgId, CompanyId = companyId, ItemCode = "RM-FLOUR", Name = "Wheat Flour", ItemType = InventoryItemType.RawMaterial, BaseUom = "KG", TrackBatch = true, TrackExpiry = true, ReorderLevel = 100 },
            new Item { OrganizationId = orgId, CompanyId = companyId, ItemCode = "FG-BREAD", Name = "White Bread Loaf", ItemType = InventoryItemType.FinishedGood, BaseUom = "EA", TrackBatch = true, TrackExpiry = true, SellingPrice = 5 },
            new Item { OrganizationId = orgId, CompanyId = companyId, ItemCode = "PK-BOX", Name = "Carton Box", ItemType = InventoryItemType.Packaging, BaseUom = "EA" }
        );
    }

    private void SeedAdminUser(Organization org, Company company)
    {
        var seedPassword = Environment.GetEnvironmentVariable("SEED_ADMIN_PASSWORD");
        if (string.IsNullOrWhiteSpace(seedPassword))
        {
            seedPassword = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(24));
            _logger.LogWarning(
                "SEED_ADMIN_PASSWORD was not set. Generated a one-time admin password for this database seed. Set SEED_ADMIN_PASSWORD before first run to choose it yourself.");
            _logger.LogWarning("Generated admin password (store securely, shown once): {Password}", seedPassword);
        }

        var admin = new AppUser
        {
            UserName = "admin",
            Email = "admin@globalerp.local",
            DisplayName = "System Administrator",
            PasswordHash = PasswordHasher.Hash(seedPassword),
            OrganizationId = org.Id,
            DefaultCompanyId = company.Id,
            PreferredLanguage = "en"
        };
        _db.Users.Add(admin);

        var role = new AppRole
        {
            OrganizationId = org.Id,
            CompanyId = company.Id,
            Code = "SYSADMIN",
            Name = "System Administrator",
            IsSystemRole = true
        };
        _db.Roles.Add(role);
        _db.UserRoles.Add(new UserRole { UserId = admin.Id, RoleId = role.Id, CompanyId = company.Id });
        _db.UserCompanyAccesses.Add(new UserCompanyAccess
        {
            UserId = admin.Id,
            OrganizationId = org.Id,
            CompanyId = company.Id
        });

        foreach (ModuleCode module in Enum.GetValues(typeof(ModuleCode)))
        {
            var perm = new Permission
            {
                Code = $"{module}.ADMIN",
                Name = $"{module} Admin",
                Module = module,
                Resource = "*"
            };
            _db.Permissions.Add(perm);
            _db.RolePermissions.Add(new RolePermission { RoleId = role.Id, PermissionId = perm.Id, Level = PermissionLevel.Admin });
        }
    }

    private void SeedNumberSequences(Guid orgId, Guid companyId)
    {
        foreach (var (code, name, prefix) in new[]
        {
            ("SO","Sales Order","SO"),("INV","Sales Invoice","INV"),("PO","Purchase Order","PO"),
            ("GRN","Goods Receipt","GRN"),("JE","Journal Entry","JE"),("EMP","Employee","EMP"),
            ("CUST","Customer","CUS"),("LEAD","Lead","LD"),("BATCH","Production Batch","BAT"),
            ("PR","Patient","PAT"),("ADM","Admission","ADM"),("APT","Appointment","APT")
        })
        {
            _db.NumberSequences.Add(new NumberSequence
            {
                OrganizationId = orgId,
                CompanyId = companyId,
                Code = code,
                Name = name,
                Prefix = prefix + "-",
                Padding = 6,
                NextNumber = 1,
                ResetPolicy = "Yearly"
            });
        }
    }

    private void SeedCoreForms(Guid orgId, Guid companyId)
    {
        AddForm(orgId, companyId, "CUSTOMER", "Customer Master", ModuleCode.CRM, "Customer", FormScope.Global, null,
            ("customerCode","Customer Code",FieldDataType.AutoNumber,true,true,"CustomerCode"),
            ("name","Customer Name",FieldDataType.Text,true,true,"Name"),
            ("customerType","Customer Type",FieldDataType.Dropdown,true,true,"CustomerType"),
            ("email","Email",FieldDataType.Email,false,true,"Email"),
            ("phone","Phone",FieldDataType.Phone,false,true,"Phone"),
            ("creditLimit","Credit Limit",FieldDataType.Currency,false,true,"CreditLimit"),
            ("customerGroup","Customer Group",FieldDataType.Dropdown,false,false,"CustomerGroup"));

        AddForm(orgId, companyId, "SUPPLIER", "Supplier Master", ModuleCode.Procurement, "Supplier", FormScope.Global, null,
            ("supplierCode","Supplier Code",FieldDataType.AutoNumber,true,true,"SupplierCode"),
            ("name","Supplier Name",FieldDataType.Text,true,true,"Name"),
            ("category","Category",FieldDataType.Dropdown,false,false,"Category"),
            ("email","Email",FieldDataType.Email,false,true,"Email"),
            ("phone","Phone",FieldDataType.Phone,false,true,"Phone"),
            ("creditDays","Credit Days",FieldDataType.Number,false,true,"CreditDays"));

        AddForm(orgId, companyId, "ITEM", "Item Master", ModuleCode.Inventory, "Item", FormScope.Global, null,
            ("itemCode","Item Code",FieldDataType.Text,true,true,"ItemCode"),
            ("name","Item Name",FieldDataType.Text,true,true,"Name"),
            ("itemType","Item Type",FieldDataType.Dropdown,true,true,"ItemType"),
            ("baseUom","Base UOM",FieldDataType.Text,true,true,"BaseUom"),
            ("barcode","Barcode",FieldDataType.Barcode,false,true,"Barcode"),
            ("sellingPrice","Selling Price",FieldDataType.Currency,false,true,"SellingPrice"),
            ("reorderLevel","Reorder Level",FieldDataType.Decimal,false,false,"ReorderLevel"));

        AddForm(orgId, companyId, "EMPLOYEE", "Employee Master", ModuleCode.HR, "Employee", FormScope.Global, null,
            ("employeeNumber","Employee Number",FieldDataType.AutoNumber,true,true,"EmployeeNumber"),
            ("firstName","First Name",FieldDataType.Text,true,true,"FirstName"),
            ("lastName","Last Name",FieldDataType.Text,true,true,"LastName"),
            ("email","Email",FieldDataType.Email,false,true,"Email"),
            ("phone","Phone",FieldDataType.Phone,false,true,"Phone"),
            ("designation","Designation",FieldDataType.Text,false,true,"Designation"),
            ("joinDate","Join Date",FieldDataType.Date,true,true,"JoinDate"));

        AddForm(orgId, companyId, "SALES_ORDER", "Sales Order", ModuleCode.Sales, "SalesOrder", FormScope.Global, null,
            ("orderNumber","Order Number",FieldDataType.AutoNumber,true,true,"OrderNumber"),
            ("orderDate","Order Date",FieldDataType.Date,true,true,"OrderDate"),
            ("customerId","Customer",FieldDataType.Lookup,true,true,"CustomerId"),
            ("channel","Channel",FieldDataType.Dropdown,true,true,"Channel"),
            ("currencyCode","Currency",FieldDataType.Text,true,true,"CurrencyCode"),
            ("grandTotal","Grand Total",FieldDataType.Currency,false,true,"GrandTotal"));

        AddForm(orgId, companyId, "PURCHASE_ORDER", "Purchase Order", ModuleCode.Procurement, "PurchaseOrder", FormScope.Global, null,
            ("poNumber","PO Number",FieldDataType.AutoNumber,true,true,"PoNumber"),
            ("poDate","PO Date",FieldDataType.Date,true,true,"PoDate"),
            ("supplierId","Supplier",FieldDataType.Lookup,true,true,"SupplierId"),
            ("grandTotal","Grand Total",FieldDataType.Currency,false,true,"GrandTotal"));

        AddForm(orgId, companyId, "PRODUCTION_BATCH", "Production Batch", ModuleCode.Production, "ProductionBatch", FormScope.Global, null,
            ("batchNumber","Batch Number",FieldDataType.AutoNumber,true,true,"BatchNumber"),
            ("finishedItemId","Finished Item",FieldDataType.Lookup,true,true,"FinishedItemId"),
            ("plannedQuantity","Planned Qty",FieldDataType.Decimal,true,true,"PlannedQuantity"),
            ("producedQuantity","Produced Qty",FieldDataType.Decimal,false,true,"ProducedQuantity"),
            ("wastageQuantity","Wastage Qty",FieldDataType.Decimal,false,true,"WastageQuantity"),
            ("costPerUnit","Cost / Unit",FieldDataType.Currency,false,true,"CostPerUnit"));
    }

    private void SeedIndustryForms(Guid orgId, Guid companyId)
    {
        AddForm(orgId, companyId, "GARAGE_JOB_CARD", "Garage Job Card", ModuleCode.IndustryOps, "IndustryOperation", FormScope.Industry, IndustryCode.AutomotiveTyreGarage,
            ("documentNumber","Job Card No",FieldDataType.AutoNumber,true,true,null),
            ("vehicleReg","Vehicle Registration",FieldDataType.Text,true,false,null),
            ("vin","VIN",FieldDataType.Text,false,false,null),
            ("odometer","Odometer",FieldDataType.Number,false,false,null),
            ("serviceType","Service Type",FieldDataType.Dropdown,true,false,null),
            ("tyreSize","Tyre Size",FieldDataType.Text,false,false,null),
            ("technicianId","Technician",FieldDataType.Lookup,false,false,null));

        AddForm(orgId, companyId, "BAKERY_VAN_TRIP", "Bakery Van Trip", ModuleCode.IndustryOps, "IndustryOperation", FormScope.Industry, IndustryCode.Bakery,
            ("documentNumber","Trip No",FieldDataType.AutoNumber,true,true,null),
            ("vanId","Van",FieldDataType.Lookup,true,false,null),
            ("route","Route",FieldDataType.Text,true,false,null),
            ("driverId","Driver",FieldDataType.Lookup,true,false,null),
            ("loadedQty","Loaded Qty",FieldDataType.Decimal,true,false,null),
            ("returnedQty","Returned Qty",FieldDataType.Decimal,false,false,null),
            ("wastageQty","Wastage Qty",FieldDataType.Decimal,false,false,null));

        AddForm(orgId, companyId, "HOTEL_RESERVATION", "Hotel Reservation", ModuleCode.IndustryOps, "HotelReservation", FormScope.Industry, IndustryCode.Hotel,
            ("reservationNumber","Reservation No",FieldDataType.AutoNumber,true,true,"ReservationNumber"),
            ("guestName","Guest Name",FieldDataType.Text,true,false,null),
            ("roomType","Room Type",FieldDataType.Dropdown,true,false,null),
            ("checkInDate","Check-in",FieldDataType.Date,true,true,"CheckInDate"),
            ("checkOutDate","Check-out",FieldDataType.Date,true,true,"CheckOutDate"),
            ("rate","Rate",FieldDataType.Currency,false,true,"Rate"));

        AddForm(orgId, companyId, "LAUNDRY_ORDER", "Laundry Order", ModuleCode.IndustryOps, "IndustryOperation", FormScope.Industry, IndustryCode.Laundry,
            ("documentNumber","Order No",FieldDataType.AutoNumber,true,true,null),
            ("pickupAddress","Pickup Address",FieldDataType.TextArea,true,false,null),
            ("deliveryAddress","Delivery Address",FieldDataType.TextArea,true,false,null),
            ("garmentCount","Garment Count",FieldDataType.Number,true,false,null),
            ("serviceLevel","Service Level",FieldDataType.Dropdown,true,false,null));

        AddForm(orgId, companyId, "IT_PROJECT", "IT Project", ModuleCode.IndustryOps, "Project", FormScope.Industry, IndustryCode.SoftwareIT,
            ("projectCode","Project Code",FieldDataType.Text,true,true,"ProjectCode"),
            ("name","Project Name",FieldDataType.Text,true,true,"Name"),
            ("projectType","Project Type",FieldDataType.Dropdown,true,true,"ProjectType"),
            ("budgetAmount","Budget",FieldDataType.Currency,false,true,"BudgetAmount"),
            ("startDate","Start Date",FieldDataType.Date,false,true,"StartDate"),
            ("endDate","End Date",FieldDataType.Date,false,true,"EndDate"));

        AddForm(orgId, companyId, "PATIENT", "Patient Registration", ModuleCode.IndustryOps, "Patient", FormScope.Industry, IndustryCode.DentalClinic,
            ("patientNumber","Patient No",FieldDataType.AutoNumber,true,true,"PatientNumber"),
            ("firstName","First Name",FieldDataType.Text,true,true,"FirstName"),
            ("lastName","Last Name",FieldDataType.Text,true,true,"LastName"),
            ("dateOfBirth","Date of Birth",FieldDataType.Date,false,true,"DateOfBirth"),
            ("phone","Phone",FieldDataType.Phone,true,true,"Phone"),
            ("bloodGroup","Blood Group",FieldDataType.Dropdown,false,true,"BloodGroup"),
            ("allergyNotes","Allergies",FieldDataType.TextArea,false,false,null));

        AddForm(orgId, companyId, "HOSPITAL_ADMISSION", "Hospital Admission", ModuleCode.IndustryOps, "Admission", FormScope.Industry, IndustryCode.MultiSpecialityHospital,
            ("admissionNumber","Admission No",FieldDataType.AutoNumber,true,true,"AdmissionNumber"),
            ("patientId","Patient",FieldDataType.Lookup,true,true,"PatientId"),
            ("ward","Ward",FieldDataType.Text,true,false,null),
            ("bedId","Bed",FieldDataType.Lookup,false,true,"BedId"),
            ("diagnosis","Diagnosis",FieldDataType.TextArea,false,true,"Diagnosis"),
            ("attendingDoctorId","Attending Doctor",FieldDataType.Lookup,false,true,"AttendingDoctorId"));

        AddForm(orgId, companyId, "WATER_BATCH", "Water Production Batch", ModuleCode.IndustryOps, "ProductionBatch", FormScope.Industry, IndustryCode.WaterManufacturing,
            ("batchNumber","Batch No",FieldDataType.AutoNumber,true,true,"BatchNumber"),
            ("bottleSize","Bottle Size (L)",FieldDataType.Dropdown,true,false,null),
            ("plannedQuantity","Planned Qty",FieldDataType.Decimal,true,true,"PlannedQuantity"),
            ("qualityCheckPassed","QC Passed",FieldDataType.Checkbox,true,false,null),
            ("expiryDate","Expiry Date",FieldDataType.Date,true,true,"ExpiryDate"));

        AddForm(orgId, companyId, "SALON_APPOINTMENT", "Salon / Spa Appointment", ModuleCode.IndustryOps, "Appointment", FormScope.Industry, IndustryCode.SalonSpa,
            ("appointmentNumber","Appointment No",FieldDataType.AutoNumber,true,true,"AppointmentNumber"),
            ("customerId","Customer",FieldDataType.Lookup,true,true,"CustomerId"),
            ("serviceType","Service",FieldDataType.Dropdown,true,true,"ServiceType"),
            ("stylistId","Stylist",FieldDataType.Lookup,true,true,"EmployeeId"),
            ("startAtUtc","Start",FieldDataType.DateTime,true,true,"StartAtUtc"),
            ("endAtUtc","End",FieldDataType.DateTime,true,true,"EndAtUtc"));

        AddForm(orgId, companyId, "RICE_MILL_BATCH", "Rice Mill Batch", ModuleCode.IndustryOps, "ProductionBatch", FormScope.Industry, IndustryCode.RiceMill,
            ("batchNumber","Batch No",FieldDataType.AutoNumber,true,true,"BatchNumber"),
            ("paddyGrade","Paddy Grade",FieldDataType.Dropdown,true,false,null),
            ("millingYieldPercent","Milling Yield %",FieldDataType.Percentage,false,false,null),
            ("brokenRiceQty","Broken Rice Qty",FieldDataType.Decimal,false,false,null),
            ("producedQuantity","Rice Produced",FieldDataType.Decimal,true,true,"ProducedQuantity"));

        AddForm(orgId, companyId, "OIL_BATCH", "Oil Production Batch", ModuleCode.IndustryOps, "ProductionBatch", FormScope.Industry, IndustryCode.OilManufacturing,
            ("batchNumber","Batch No",FieldDataType.AutoNumber,true,true,"BatchNumber"),
            ("oilType","Oil Type",FieldDataType.Dropdown,true,false,null),
            ("rawSeedQty","Raw Seed Qty",FieldDataType.Decimal,true,false,null),
            ("producedQuantity","Oil Produced (L)",FieldDataType.Decimal,true,true,"ProducedQuantity"),
            ("ffAPercent","FFA %",FieldDataType.Percentage,false,false,null));

        AddForm(orgId, companyId, "SPICE_BLEND", "Spice Blend Batch", ModuleCode.IndustryOps, "ProductionBatch", FormScope.Industry, IndustryCode.SpicesMasala,
            ("batchNumber","Batch No",FieldDataType.AutoNumber,true,true,"BatchNumber"),
            ("blendName","Blend Name",FieldDataType.Text,true,false,null),
            ("recipeVersion","Recipe Version",FieldDataType.Text,true,false,null),
            ("producedQuantity","Produced Qty",FieldDataType.Decimal,true,true,"ProducedQuantity"),
            ("packSize","Pack Size",FieldDataType.Dropdown,true,false,null));

        AddForm(orgId, companyId, "ICE_CREAM_BATCH", "Ice Cream Batch", ModuleCode.IndustryOps, "ProductionBatch", FormScope.Industry, IndustryCode.IceCream,
            ("batchNumber","Batch No",FieldDataType.AutoNumber,true,true,"BatchNumber"),
            ("flavor","Flavor",FieldDataType.Dropdown,true,false,null),
            ("coldStoreTemp","Cold Store Temp °C",FieldDataType.Decimal,true,false,null),
            ("producedQuantity","Produced Qty",FieldDataType.Decimal,true,true,"ProducedQuantity"),
            ("expiryDate","Expiry",FieldDataType.Date,true,true,"ExpiryDate"));

        AddForm(orgId, companyId, "EYE_APPOINTMENT", "Eye Clinic Visit", ModuleCode.IndustryOps, "Appointment", FormScope.Industry, IndustryCode.EyeClinic,
            ("appointmentNumber","Visit No",FieldDataType.AutoNumber,true,true,"AppointmentNumber"),
            ("patientId","Patient",FieldDataType.Lookup,true,true,"PatientId"),
            ("serviceType","Visit Type",FieldDataType.Dropdown,true,true,"ServiceType"),
            ("rightEyeSphere","Right Eye Sphere",FieldDataType.Decimal,false,false,null),
            ("leftEyeSphere","Left Eye Sphere",FieldDataType.Decimal,false,false,null),
            ("prescriptionNotes","Prescription",FieldDataType.RichText,false,false,null));

        AddForm(orgId, companyId, "RESTAURANT_ORDER", "Restaurant Order", ModuleCode.IndustryOps, "PosSale", FormScope.Industry, IndustryCode.Restaurant,
            ("ticketNumber","Ticket No",FieldDataType.AutoNumber,true,true,"TicketNumber"),
            ("tableNumber","Table",FieldDataType.Text,false,false,null),
            ("orderType","Order Type",FieldDataType.Dropdown,true,false,null),
            ("grandTotal","Total",FieldDataType.Currency,true,true,"GrandTotal"),
            ("paymentMethod","Payment Method",FieldDataType.Dropdown,true,true,"PaymentMethod"));

        AddForm(orgId, companyId, "CATERING_EVENT", "Catering Event", ModuleCode.IndustryOps, "IndustryOperation", FormScope.Industry, IndustryCode.Catering,
            ("documentNumber","Event No",FieldDataType.AutoNumber,true,true,null),
            ("eventName","Event Name",FieldDataType.Text,true,false,null),
            ("eventDate","Event Date",FieldDataType.DateTime,true,false,null),
            ("guestCount","Guest Count",FieldDataType.Number,true,false,null),
            ("menuPackage","Menu Package",FieldDataType.Dropdown,true,false,null),
            ("venueAddress","Venue",FieldDataType.TextArea,true,false,null));

        AddForm(orgId, companyId, "FOOTWEAR_STYLE", "Footwear Style", ModuleCode.IndustryOps, "Item", FormScope.Industry, IndustryCode.Footwear,
            ("itemCode","Style Code",FieldDataType.Text,true,true,"ItemCode"),
            ("name","Style Name",FieldDataType.Text,true,true,"Name"),
            ("colour","Colour",FieldDataType.Text,true,false,null),
            ("sizeRange","Size Range",FieldDataType.Text,true,false,null),
            ("gender","Gender",FieldDataType.Dropdown,false,false,null),
            ("sellingPrice","Price",FieldDataType.Currency,true,true,"SellingPrice"));

        AddForm(orgId, companyId, "FRESH_FOOD_VAN", "Fresh Food Van Sales", ModuleCode.IndustryOps, "IndustryOperation", FormScope.Industry, IndustryCode.FreshFood,
            ("documentNumber","Trip No",FieldDataType.AutoNumber,true,true,null),
            ("route","Route",FieldDataType.Text,true,false,null),
            ("coldChainOk","Cold Chain OK",FieldDataType.Checkbox,true,false,null),
            ("loadedQty","Loaded Qty",FieldDataType.Decimal,true,false,null),
            ("soldQty","Sold Qty",FieldDataType.Decimal,false,false,null),
            ("returnedQty","Returned Qty",FieldDataType.Decimal,false,false,null));

        AddForm(orgId, companyId, "PACKAGING_JOB", "Packaging Job", ModuleCode.IndustryOps, "IndustryOperation", FormScope.Industry, IndustryCode.PackagingMaterials,
            ("documentNumber","Job No",FieldDataType.AutoNumber,true,true,null),
            ("materialType","Material Type",FieldDataType.Dropdown,true,false,null),
            ("dimensions","Dimensions",FieldDataType.Text,true,false,null),
            ("printRequired","Print Required",FieldDataType.Checkbox,false,false,null),
            ("quantity","Quantity",FieldDataType.Number,true,false,null));
    }

    private void AddForm(
        Guid orgId,
        Guid companyId,
        string code,
        string name,
        ModuleCode module,
        string entityType,
        FormScope scope,
        IndustryCode? industry,
        params (string Key, string Label, FieldDataType Type, bool Required, bool Core, string? CoreProp)[] fields)
    {
        var form = new FormDefinition
        {
            OrganizationId = orgId,
            CompanyId = companyId,
            Code = code,
            Name = name,
            Module = module,
            EntityType = entityType,
            Scope = scope,
            IndustryCode = industry,
            Version = 1,
            IsActive = true
        };
        _db.FormDefinitions.Add(form);

        var tab = new FormTab { FormDefinitionId = form.Id, Name = "General", SortOrder = 1 };
        _db.FormTabs.Add(tab);
        var section = new FormSection { FormTabId = tab.Id, Name = "Details", SortOrder = 1, Columns = 2 };
        _db.FormSections.Add(section);

        var order = 1;
        foreach (var f in fields)
        {
            var field = new FieldDefinition
            {
                OrganizationId = orgId,
                CompanyId = companyId,
                FormDefinitionId = form.Id,
                FormSectionId = section.Id,
                FieldKey = f.Key,
                Label = f.Label,
                DataType = f.Type,
                IsRequired = f.Required,
                IsCoreField = f.Core,
                CorePropertyName = f.CoreProp,
                IsVisible = true,
                ShowInList = order <= 4,
                IsSearchable = f.Type is FieldDataType.Text or FieldDataType.Email or FieldDataType.Phone or FieldDataType.AutoNumber,
                IsFilterable = f.Type is FieldDataType.Dropdown or FieldDataType.Lookup,
                SortOrder = order,
                ListColumnOrder = order <= 4 ? order : null,
                IsActive = true
            };
            _db.FieldDefinitions.Add(field);

            if (f.Type == FieldDataType.Dropdown)
            {
                var options = f.Key switch
                {
                    "customerType" => new[] { "Retail", "Wholesale", "Corporate", "HotelRestaurant", "Premium" },
                    "customerGroup" => new[] { "Regular", "Wholesale", "Corporate", "Loyalty", "New" },
                    "category" => new[] { "RawMaterial", "Packaging", "Services", "Equipment" },
                    "itemType" => new[] { "RawMaterial", "SemiFinished", "FinishedGood", "Consumable", "Packaging" },
                    "channel" => new[] { "Direct", "POS", "Online", "VanSales", "Marketplace" },
                    "serviceType" or "serviceLevel" or "visitType" => new[] { "Standard", "Premium", "Express", "Consultation" },
                    "bottleSize" => new[] { "0.5", "1", "1.5", "5", "20" },
                    "oilType" => new[] { "Sunflower", "Palm", "Coconut", "Olive", "Mustard" },
                    "flavor" => new[] { "Vanilla", "Chocolate", "Strawberry", "Mango", "Pistachio" },
                    "paddyGrade" => new[] { "A", "B", "C" },
                    "packSize" => new[] { "50g", "100g", "250g", "500g", "1kg" },
                    "orderType" => new[] { "DineIn", "Takeaway", "Delivery" },
                    "paymentMethod" => new[] { "Cash", "Card", "UPI", "Wallet" },
                    "menuPackage" => new[] { "Silver", "Gold", "Platinum" },
                    "gender" => new[] { "Men", "Women", "Unisex", "Kids" },
                    "roomType" => new[] { "Standard", "Deluxe", "Suite" },
                    "projectType" => new[] { "FixedPrice", "TimeAndMaterial", "AMC", "Retainer" },
                    "bloodGroup" => new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" },
                    "materialType" => new[] { "Corrugated", "Flexible", "Rigid", "Labels" },
                    _ => new[] { "Option1", "Option2", "Option3" }
                };
                var i = 1;
                foreach (var opt in options)
                {
                    _db.FieldOptions.Add(new FieldOption
                    {
                        FieldDefinitionId = field.Id,
                        Value = opt,
                        Label = opt,
                        SortOrder = i++
                    });
                }
            }

            order++;
        }
    }

    private void SeedSampleWorkflow(Guid orgId, Guid companyId)
    {
        var wf = new WorkflowDefinition
        {
            OrganizationId = orgId,
            CompanyId = companyId,
            Code = "PO_APPROVAL",
            Name = "Purchase Order Approval",
            Module = ModuleCode.Procurement,
            EntityType = "PurchaseOrder",
            IsActive = true
        };
        _db.WorkflowDefinitions.Add(wf);
        _db.WorkflowSteps.AddRange(
            new WorkflowStep { WorkflowDefinitionId = wf.Id, StepOrder = 1, Name = "Department Head", ApproverType = "Role", ApproverValue = "DEPT_HEAD" },
            new WorkflowStep { WorkflowDefinitionId = wf.Id, StepOrder = 2, Name = "Finance Approval", ApproverType = "AmountBased", ApproverValue = "FINANCE", MinAmount = 5000 }
        );
    }
}
