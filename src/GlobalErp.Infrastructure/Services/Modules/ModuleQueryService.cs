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
        var beds = await _db.HospitalBeds.CountAsync(x => x.OrganizationId == organizationId, ct);
        return new
        {
            customers, items, employees, salesOrders, purchaseOrders, forms, industries, openAlerts, beds,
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
}
