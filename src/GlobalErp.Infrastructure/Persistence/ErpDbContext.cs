using GlobalErp.Domain.Ai;
using GlobalErp.Domain.Analytics;
using GlobalErp.Domain.Audit;
using GlobalErp.Domain.Budget;
using GlobalErp.Domain.Common;
using GlobalErp.Domain.Crm;
using GlobalErp.Domain.Finance;
using GlobalErp.Domain.HR;
using GlobalErp.Domain.Industries;
using GlobalErp.Domain.Inventory;
using GlobalErp.Domain.Metadata;
using GlobalErp.Domain.Notifications;
using GlobalErp.Domain.Organization;
using GlobalErp.Domain.Packaging;
using GlobalErp.Domain.Pricing;
using GlobalErp.Domain.Procurement;
using GlobalErp.Domain.Production;
using GlobalErp.Domain.Sales;
using GlobalErp.Domain.Security;
using GlobalErp.Domain.Tax;
using GlobalErp.Domain.Wms;
using GlobalErp.Domain.Workflow;
using Microsoft.EntityFrameworkCore;

namespace GlobalErp.Infrastructure.Persistence;

public class ErpDbContext : DbContext
{
    public ErpDbContext(DbContextOptions<ErpDbContext> options) : base(options) { }

    // Organization
    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<IndustryTemplate> IndustryTemplates => Set<IndustryTemplate>();
    public DbSet<CompanyIndustry> CompanyIndustries => Set<CompanyIndustry>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<ExchangeRate> ExchangeRates => Set<ExchangeRate>();
    public DbSet<Language> Languages => Set<Language>();
    public DbSet<CostCenter> CostCenters => Set<CostCenter>();
    public DbSet<ProfitCenter> ProfitCenters => Set<ProfitCenter>();

    // Metadata
    public DbSet<FormDefinition> FormDefinitions => Set<FormDefinition>();
    public DbSet<FormTab> FormTabs => Set<FormTab>();
    public DbSet<FormSection> FormSections => Set<FormSection>();
    public DbSet<FieldDefinition> FieldDefinitions => Set<FieldDefinition>();
    public DbSet<FieldOption> FieldOptions => Set<FieldOption>();
    public DbSet<FieldValidationRule> FieldValidationRules => Set<FieldValidationRule>();
    public DbSet<EntityExtensionValue> EntityExtensionValues => Set<EntityExtensionValue>();
    public DbSet<ModuleDefinition> ModuleDefinitions => Set<ModuleDefinition>();
    public DbSet<CompanyModuleActivation> CompanyModuleActivations => Set<CompanyModuleActivation>();
    public DbSet<NumberSequence> NumberSequences => Set<NumberSequence>();
    public DbSet<TranslationEntry> TranslationEntries => Set<TranslationEntry>();

    // Security
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<AppRole> Roles => Set<AppRole>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserCompanyAccess> UserCompanyAccesses => Set<UserCompanyAccess>();
    public DbSet<RuntimeSetting> RuntimeSettings => Set<RuntimeSetting>();

    // Finance / Tax
    public DbSet<ChartOfAccount> ChartOfAccounts => Set<ChartOfAccount>();
    public DbSet<FiscalPeriod> FiscalPeriods => Set<FiscalPeriod>();
    public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();
    public DbSet<JournalLine> JournalLines => Set<JournalLine>();
    public DbSet<BankAccount> BankAccounts => Set<BankAccount>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Receipt> Receipts => Set<Receipt>();
    public DbSet<FixedAsset> FixedAssets => Set<FixedAsset>();
    public DbSet<AccountingMapping> AccountingMappings => Set<AccountingMapping>();
    public DbSet<TaxCode> TaxCodes => Set<TaxCode>();
    public DbSet<TaxDocument> TaxDocuments => Set<TaxDocument>();
    public DbSet<EWayBill> EWayBills => Set<EWayBill>();
    public DbSet<HsnSacCode> HsnSacCodes => Set<HsnSacCode>();

    // HR / CRM
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<PayrollRun> PayrollRuns => Set<PayrollRun>();
    public DbSet<PayrollLine> PayrollLines => Set<PayrollLine>();
    public DbSet<SalaryComponent> SalaryComponents => Set<SalaryComponent>();
    public DbSet<EmployeeClaim> EmployeeClaims => Set<EmployeeClaim>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<Campaign> Campaigns => Set<Campaign>();
    public DbSet<CustomerInteraction> CustomerInteractions => Set<CustomerInteraction>();
    public DbSet<CustomerComplaint> CustomerComplaints => Set<CustomerComplaint>();

    // Procurement / Inventory / WMS
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<PurchaseRequisition> PurchaseRequisitions => Set<PurchaseRequisition>();
    public DbSet<PurchaseRequisitionLine> PurchaseRequisitionLines => Set<PurchaseRequisitionLine>();
    public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
    public DbSet<PurchaseOrderLine> PurchaseOrderLines => Set<PurchaseOrderLine>();
    public DbSet<GoodsReceipt> GoodsReceipts => Set<GoodsReceipt>();
    public DbSet<SupplierInvoice> SupplierInvoices => Set<SupplierInvoice>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<UnitOfMeasure> UnitsOfMeasure => Set<UnitOfMeasure>();
    public DbSet<UomConversion> UomConversions => Set<UomConversion>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<StockBalance> StockBalances => Set<StockBalance>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<StockCount> StockCounts => Set<StockCount>();
    public DbSet<WarehouseZone> WarehouseZones => Set<WarehouseZone>();
    public DbSet<StorageLocation> StorageLocations => Set<StorageLocation>();
    public DbSet<Pallet> Pallets => Set<Pallet>();
    public DbSet<WmsTask> WmsTasks => Set<WmsTask>();
    public DbSet<ScanEvent> ScanEvents => Set<ScanEvent>();

    // Packaging / Production / Pricing / Sales
    public DbSet<PackageDefinition> PackageDefinitions => Set<PackageDefinition>();
    public DbSet<PackageInstance> PackageInstances => Set<PackageInstance>();
    public DbSet<PackageContent> PackageContents => Set<PackageContent>();
    public DbSet<BillOfMaterials> BillsOfMaterials => Set<BillOfMaterials>();
    public DbSet<BomLine> BomLines => Set<BomLine>();
    public DbSet<ProductionBatch> ProductionBatches => Set<ProductionBatch>();
    public DbSet<ProductionConsumption> ProductionConsumptions => Set<ProductionConsumption>();
    public DbSet<PriceList> PriceLists => Set<PriceList>();
    public DbSet<PriceListItem> PriceListItems => Set<PriceListItem>();
    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<SalesOrder> SalesOrders => Set<SalesOrder>();
    public DbSet<SalesOrderLine> SalesOrderLines => Set<SalesOrderLine>();
    public DbSet<SalesInvoice> SalesInvoices => Set<SalesInvoice>();
    public DbSet<PosSale> PosSales => Set<PosSale>();

    // Workflow / Notifications / AI / Budget / Audit / Analytics
    public DbSet<WorkflowDefinition> WorkflowDefinitions => Set<WorkflowDefinition>();
    public DbSet<WorkflowStep> WorkflowSteps => Set<WorkflowStep>();
    public DbSet<WorkflowInstance> WorkflowInstances => Set<WorkflowInstance>();
    public DbSet<WorkflowAction> WorkflowActions => Set<WorkflowAction>();
    public DbSet<NotificationTemplate> NotificationTemplates => Set<NotificationTemplate>();
    public DbSet<NotificationMessage> NotificationMessages => Set<NotificationMessage>();
    public DbSet<AiAgentDefinition> AiAgentDefinitions => Set<AiAgentDefinition>();
    public DbSet<AiRecommendation> AiRecommendations => Set<AiRecommendation>();
    public DbSet<UserInstruction> UserInstructions => Set<UserInstruction>();
    public DbSet<VoiceOperationLog> VoiceOperationLogs => Set<VoiceOperationLog>();
    public DbSet<BudgetPlan> BudgetPlans => Set<BudgetPlan>();
    public DbSet<BudgetLine> BudgetLines => Set<BudgetLine>();
    public DbSet<TargetDefinition> TargetDefinitions => Set<TargetDefinition>();
    public DbSet<ManagementAlert> ManagementAlerts => Set<ManagementAlert>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<DataChangeHistory> DataChangeHistories => Set<DataChangeHistory>();
    public DbSet<ReportDefinition> ReportDefinitions => Set<ReportDefinition>();
    public DbSet<DashboardDefinition> DashboardDefinitions => Set<DashboardDefinition>();
    public DbSet<KpiDefinition> KpiDefinitions => Set<KpiDefinition>();

    // Industry ops
    public DbSet<IndustryOperation> IndustryOperations => Set<IndustryOperation>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<HospitalBed> HospitalBeds => Set<HospitalBed>();
    public DbSet<Admission> Admissions => Set<Admission>();
    public DbSet<HotelRoom> HotelRooms => Set<HotelRoom>();
    public DbSet<HotelReservation> HotelReservations => Set<HotelReservation>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectTask> ProjectTasks => Set<ProjectTask>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var rowVersion = modelBuilder.Entity(entityType.ClrType)
                    .Property(nameof(BaseEntity.RowVersion));

                // SQL Server rowversion; avoid SQLite BLOB column types in migrations.
                if (Database.IsSqlServer())
                    rowVersion.IsRowVersion();
                else
                    rowVersion.IsConcurrencyToken();
            }

            foreach (var property in entityType.GetProperties())
            {
                if (property.ClrType == typeof(decimal) || property.ClrType == typeof(decimal?))
                    property.SetPrecision(18);
                if (property.ClrType == typeof(decimal) || property.ClrType == typeof(decimal?))
                    property.SetScale(4);
            }
        }

        modelBuilder.Entity<Organization>().HasIndex(x => x.Code).IsUnique();
        modelBuilder.Entity<Company>().HasIndex(x => new { x.OrganizationId, x.Code }).IsUnique();
        modelBuilder.Entity<FormDefinition>().HasIndex(x => new { x.OrganizationId, x.CompanyId, x.Code, x.Version });
        modelBuilder.Entity<FieldDefinition>().HasIndex(x => new { x.FormDefinitionId, x.FieldKey });
        modelBuilder.Entity<EntityExtensionValue>().HasIndex(x => new { x.EntityType, x.EntityId, x.FieldKey });
        modelBuilder.Entity<Item>().HasIndex(x => new { x.OrganizationId, x.CompanyId, x.ItemCode });
        modelBuilder.Entity<Customer>().HasIndex(x => new { x.OrganizationId, x.CompanyId, x.CustomerCode });
        modelBuilder.Entity<Employee>().HasIndex(x => new { x.OrganizationId, x.CompanyId, x.EmployeeNumber });
        modelBuilder.Entity<AppUser>().HasIndex(x => x.UserName).IsUnique();
        modelBuilder.Entity<AppUser>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<NumberSequence>().HasIndex(x => new { x.OrganizationId, x.CompanyId, x.Code }).IsUnique();
        modelBuilder.Entity<StockBalance>().HasIndex(x => new { x.ItemId, x.WarehouseId, x.BatchNumber });
        modelBuilder.Entity<HospitalBed>().HasIndex(x => new { x.CompanyId, x.BedNumber });

        modelBuilder.Entity<Company>()
            .HasOne(x => x.Organization)
            .WithMany(x => x.Companies)
            .HasForeignKey(x => x.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<FieldDefinition>()
            .HasOne(x => x.FormDefinition)
            .WithMany(x => x.Fields)
            .HasForeignKey(x => x.FormDefinitionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<FormTab>()
            .HasOne(x => x.FormDefinition)
            .WithMany(x => x.Tabs)
            .HasForeignKey(x => x.FormDefinitionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<FormSection>()
            .HasOne(x => x.FormTab)
            .WithMany(x => x.Sections)
            .HasForeignKey(x => x.FormTabId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<FieldOption>()
            .HasOne(x => x.FieldDefinition)
            .WithMany(x => x.Options)
            .HasForeignKey(x => x.FieldDefinitionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<JournalLine>()
            .HasOne(x => x.JournalEntry)
            .WithMany(x => x.Lines)
            .HasForeignKey(x => x.JournalEntryId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SalesOrderLine>()
            .HasOne(x => x.SalesOrder)
            .WithMany(x => x.Lines)
            .HasForeignKey(x => x.SalesOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PurchaseOrderLine>()
            .HasOne(x => x.PurchaseOrder)
            .WithMany(x => x.Lines)
            .HasForeignKey(x => x.PurchaseOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<BomLine>()
            .HasOne(x => x.BillOfMaterials)
            .WithMany(x => x.Lines)
            .HasForeignKey(x => x.BillOfMaterialsId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PackageContent>()
            .HasOne(x => x.PackageInstance)
            .WithMany(x => x.Contents)
            .HasForeignKey(x => x.PackageInstanceId)
            .OnDelete(DeleteBehavior.Cascade);

        // Ignore computed property
        modelBuilder.Entity<StockBalance>().Ignore(x => x.QuantityAvailable);
        modelBuilder.Entity<BudgetLine>().Ignore(x => x.RemainingAmount);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Modified)
            {
                entry.Entity.ModifiedAtUtc = DateTime.UtcNow;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
