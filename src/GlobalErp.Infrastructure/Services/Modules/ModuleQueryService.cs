using GlobalErp.Application.Services.Modules;
using GlobalErp.Domain.Crm;
using GlobalErp.Domain.Enums;
using GlobalErp.Domain.Inventory;
using GlobalErp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GlobalErp.Infrastructure.Services.Modules;

public class ModuleQueryService : IModuleQueryService
{
    private readonly ErpDbContext _db;
    public ModuleQueryService(ErpDbContext db) => _db = db;

    public async Task<object> GetDashboardAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default)
    {
        var customers = await _db.Customers.CountAsync(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId), ct);
        var items = await _db.Items.CountAsync(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId), ct);
        var employees = await _db.Employees.CountAsync(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId), ct);
        var salesOrders = await _db.SalesOrders.CountAsync(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId), ct);
        var purchaseOrders = await _db.PurchaseOrders.CountAsync(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId), ct);
        var forms = await _db.FormDefinitions.CountAsync(x => x.OrganizationId == organizationId && x.IsActive, ct);
        var industries = await _db.CompanyIndustries.CountAsync(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId), ct);
        var openAlerts = await _db.ManagementAlerts.CountAsync(x => x.OrganizationId == organizationId && x.Status == "Open", ct);
        var unreadNotifications = await _db.NotificationMessages.CountAsync(x => x.OrganizationId == organizationId && !x.IsRead, ct);
        var aiAgents = await _db.AiAgentDefinitions.CountAsync(x => x.OrganizationId == organizationId && x.IsActive, ct);
        var instructions = await _db.UserInstructions.CountAsync(x => x.OrganizationId == organizationId && x.IsActive, ct);
        var beds = await _db.HospitalBeds.CountAsync(x => x.OrganizationId == organizationId, ct);
        return new
        {
            customers, items, employees, salesOrders, purchaseOrders, forms, industries, openAlerts,
            unreadNotifications, aiAgents, instructions, beds,
            modules = Enum.GetNames(typeof(ModuleCode)),
            message = "Global multi-industry ERP operational dashboard"
        };
    }

    public async Task<IReadOnlyList<object>> ListCustomersAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default) =>
        await _db.Customers.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId) && !x.IsDeleted)
            .OrderBy(x => x.Name)
            .Select(x => (object)new { x.Id, x.CustomerCode, x.Name, x.CustomerType, x.Email, x.Phone, x.CreditLimit, x.IsActive })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<object>> ListLeadsAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default) =>
        await _db.Leads.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId) && !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => (object)new { x.Id, x.LeadNumber, x.Name, Status = x.Status.ToString(), x.Email, x.Phone, x.Source })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<object>> ListSuppliersAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default) =>
        await _db.Suppliers.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId) && !x.IsDeleted)
            .OrderBy(x => x.Name)
            .Select(x => (object)new { x.Id, x.SupplierCode, x.Name, x.Category, x.Email, x.Phone, x.IsActive })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<object>> ListItemsAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default) =>
        await _db.Items.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId) && !x.IsDeleted)
            .OrderBy(x => x.ItemCode)
            .Select(x => (object)new { x.Id, x.ItemCode, x.Name, ItemType = x.ItemType.ToString(), x.BaseUom, x.SellingPrice, x.IsActive })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<object>> ListWarehousesAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default) =>
        await _db.Warehouses.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId) && !x.IsDeleted)
            .OrderBy(x => x.Code)
            .Select(x => (object)new { x.Id, x.Code, x.Name, x.IsActive })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<object>> ListEmployeesAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default) =>
        await _db.Employees.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId) && !x.IsDeleted)
            .OrderBy(x => x.EmployeeNumber)
            .Select(x => (object)new { x.Id, x.EmployeeNumber, x.FirstName, x.LastName, x.Email, x.Designation, x.Status })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<object>> ListSalesOrdersAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default) =>
        await _db.SalesOrders.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId) && !x.IsDeleted)
            .OrderByDescending(x => x.OrderDate)
            .Select(x => (object)new { x.Id, x.OrderNumber, x.OrderDate, x.Channel, Status = x.Status.ToString(), x.GrandTotal, x.CurrencyCode })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<object>> ListPurchaseOrdersAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default) =>
        await _db.PurchaseOrders.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId) && !x.IsDeleted)
            .OrderByDescending(x => x.PoDate)
            .Select(x => (object)new { x.Id, x.PoNumber, x.PoDate, Status = x.Status.ToString(), x.GrandTotal, x.CurrencyCode })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<object>> ListChartOfAccountsAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default) =>
        await _db.ChartOfAccounts.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == null || x.CompanyId == companyId) && !x.IsDeleted)
            .OrderBy(x => x.AccountCode)
            .Select(x => (object)new { x.Id, x.AccountCode, x.AccountName, AccountType = x.AccountType.ToString(), x.IsActive })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<object>> ListJournalsAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default) =>
        await _db.JournalEntries.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId) && !x.IsDeleted)
            .OrderByDescending(x => x.JournalDate)
            .Take(100)
            .Select(x => (object)new { x.Id, x.JournalNumber, x.JournalDate, Status = x.Status.ToString(), x.Description })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<object>> ListTaxCodesAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default) =>
        await _db.TaxCodes.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == null || x.CompanyId == companyId) && !x.IsDeleted)
            .OrderBy(x => x.Code)
            .Select(x => (object)new { x.Id, x.Code, x.Name, x.Rate, x.CountryCode, x.IsActive })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<object>> ListBomsAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default) =>
        await _db.BillsOfMaterials.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId) && !x.IsDeleted)
            .OrderBy(x => x.BomCode)
            .Select(x => (object)new { x.Id, x.BomCode, x.Name, x.Version, x.IsActive })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<object>> ListProductionBatchesAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default) =>
        await _db.ProductionBatches.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId) && !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => (object)new { x.Id, x.BatchNumber, Status = x.Status.ToString(), x.PlannedQuantity, x.ProducedQuantity })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<object>> ListPriceListsAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default) =>
        await _db.PriceLists.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId) && !x.IsDeleted)
            .OrderBy(x => x.Code)
            .Select(x => (object)new { x.Id, x.Code, x.Name, x.CurrencyCode, x.IsActive })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<object>> ListWorkflowsAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default) =>
        await _db.WorkflowDefinitions.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == null || x.CompanyId == companyId) && x.IsActive)
            .OrderBy(x => x.Code)
            .Select(x => (object)new { x.Id, x.Code, x.Name, Module = x.Module.ToString(), x.IsActive })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<object>> ListBudgetsAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default) =>
        await _db.BudgetPlans.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId) && !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => (object)new { x.Id, x.Code, x.Name, Period = x.PeriodType.ToString(), Status = x.Status.ToString() })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<object>> ListKpisAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default) =>
        await _db.KpiDefinitions.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == null || x.CompanyId == companyId) && x.IsActive)
            .OrderBy(x => x.Code)
            .Select(x => (object)new { x.Id, x.Code, x.Name, x.FormulaKey, x.Unit, Module = x.Module.HasValue ? x.Module.ToString() : null })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<object>> ListWmsTasksAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default) =>
        await _db.WmsTasks.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId) && !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Take(100)
            .Select(x => (object)new { x.Id, x.TaskNumber, x.TaskType, Status = x.Status.ToString(), x.WarehouseId })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<object>> ListIndustryTemplatesAsync(CancellationToken ct = default) =>
        await _db.IndustryTemplates.AsNoTracking().Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .Select(x => (object)new { x.Id, Code = x.Code.ToString(), x.Name, x.Description, x.Version })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<object>> ListCompaniesAsync(Guid organizationId, CancellationToken ct = default) =>
        await _db.Companies.AsNoTracking().Where(x => x.OrganizationId == organizationId && x.IsActive)
            .Select(x => (object)new { x.Id, x.Code, x.Name, x.CountryCode, x.FunctionalCurrency, Industry = x.PrimaryIndustry.ToString() })
            .ToListAsync(ct);

    public async Task<IReadOnlyList<object>> ListFormsSummaryAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default)
    {
        var forms = await _db.FormDefinitions.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && x.IsActive && (companyId == null || x.CompanyId == null || x.CompanyId == companyId))
            .OrderBy(x => x.Name)
            .Select(x => new { x.Id, x.Code, x.Name, Module = x.Module.ToString(), x.EntityType, Scope = x.Scope.ToString(), Industry = x.IndustryCode, x.Version })
            .ToListAsync(ct);
        var fieldCounts = await _db.FieldDefinitions.AsNoTracking()
            .Where(f => f.IsActive)
            .GroupBy(f => f.FormDefinitionId)
            .Select(g => new { FormId = g.Key, Count = g.Count() })
            .ToListAsync(ct);
        var map = fieldCounts.ToDictionary(x => x.FormId, x => x.Count);
        return forms.Select(x => (object)new
        {
            x.Id, x.Code, x.Name, x.Module, x.EntityType, x.Scope,
            Industry = x.Industry.HasValue ? x.Industry.ToString() : null,
            FieldCount = map.GetValueOrDefault(x.Id),
            x.Version
        }).ToList();
    }

    public async Task<IReadOnlyList<object>> ListAlertsAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default) =>
        await _db.ManagementAlerts.AsNoTracking()
            .Where(x => x.OrganizationId == organizationId && (companyId == null || x.CompanyId == companyId))
            .OrderByDescending(x => x.CreatedAtUtc)
            .Take(50)
            .Select(x => (object)new { x.Id, x.AlertType, x.Severity, x.Title, x.Status, x.DueDate })
            .ToListAsync(ct);

    public async Task<object> CreateCustomerAsync(Guid organizationId, Guid companyId, string name, string? email, string? phone, CancellationToken ct = default)
    {
        var seq = await _db.NumberSequences.FirstAsync(x => x.OrganizationId == organizationId && x.CompanyId == companyId && x.Code == "CUST", ct);
        var code = $"{seq.Prefix}{seq.NextNumber.ToString().PadLeft(seq.Padding, '0')}";
        seq.NextNumber++;
        var customer = new Customer
        {
            OrganizationId = organizationId,
            CompanyId = companyId,
            CustomerCode = code,
            Name = name,
            Email = email,
            Phone = phone,
            CustomerType = "Retail"
        };
        _db.Customers.Add(customer);
        await _db.SaveChangesAsync(ct);
        return new { customer.Id, customer.CustomerCode, customer.Name };
    }

    public async Task<object> CreateItemAsync(Guid organizationId, Guid companyId, string code, string name, InventoryItemType type, decimal price, CancellationToken ct = default)
    {
        var item = new Item
        {
            OrganizationId = organizationId,
            CompanyId = companyId,
            ItemCode = code,
            Name = name,
            ItemType = type,
            SellingPrice = price,
            BaseUom = "EA"
        };
        _db.Items.Add(item);
        await _db.SaveChangesAsync(ct);
        return new { item.Id, item.ItemCode, item.Name };
    }

    public async Task<object> CreateLeadAsync(Guid organizationId, Guid companyId, string name, string? email, string? phone, CancellationToken ct = default)
    {
        var lead = new Lead
        {
            OrganizationId = organizationId,
            CompanyId = companyId,
            LeadNumber = $"LD-{DateTime.UtcNow:yyyyMMddHHmmss}",
            Name = name,
            Email = email,
            Phone = phone,
            Status = LeadStatus.New,
            Source = "Manual"
        };
        _db.Leads.Add(lead);
        await _db.SaveChangesAsync(ct);
        return new { lead.Id, lead.LeadNumber, lead.Name };
    }

    public async Task<object> CreateWarehouseAsync(Guid organizationId, Guid companyId, string code, string name, CancellationToken ct = default)
    {
        var wh = new Warehouse
        {
            OrganizationId = organizationId,
            CompanyId = companyId,
            Code = code,
            Name = name,
            IsActive = true
        };
        _db.Warehouses.Add(wh);
        await _db.SaveChangesAsync(ct);
        return new { wh.Id, wh.Code, wh.Name };
    }
}
