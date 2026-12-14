using GlobalErp.Application.Services.Modules;
using GlobalErp.Application.Services.Security;
using GlobalErp.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GlobalErp.Web.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ModulesController : ControllerBase
{
    private readonly IModuleQueryService _modules;
    private readonly ITenantContext _tenant;

    public ModulesController(IModuleQueryService modules, ITenantContext tenant)
    {
        _modules = modules;
        _tenant = tenant;
    }

    private (Guid OrgId, Guid CompanyId) RequireCompanyTenant()
    {
        if (!_tenant.IsAuthenticated || _tenant.OrganizationId is null || _tenant.CompanyId is null)
            throw new UnauthorizedAccessException("Authenticated company context required.");
        return (_tenant.OrganizationId.Value, _tenant.CompanyId.Value);
    }

    private (Guid OrgId, Guid? CompanyId) RequireTenant()
    {
        if (!_tenant.IsAuthenticated || _tenant.OrganizationId is null)
            throw new UnauthorizedAccessException("Authenticated tenant context required.");
        return (_tenant.OrganizationId.Value, _tenant.CompanyId);
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.GetDashboardAsync(orgId, companyId, ct));
    }

    [HttpGet("customers")]
    public async Task<IActionResult> Customers(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.ListCustomersAsync(orgId, companyId, ct));
    }

    [HttpPost("customers")]
    public async Task<IActionResult> CreateCustomer([FromBody] CreatePartyRequest request, CancellationToken ct)
    {
        var (orgId, companyId) = RequireCompanyTenant();
        return Ok(await _modules.CreateCustomerAsync(orgId, companyId, request.Name, request.Email, request.Phone, ct));
    }

    [HttpGet("leads")]
    public async Task<IActionResult> Leads(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.ListLeadsAsync(orgId, companyId, ct));
    }

    [HttpPost("leads")]
    public async Task<IActionResult> CreateLead([FromBody] CreatePartyRequest request, CancellationToken ct)
    {
        var (orgId, companyId) = RequireCompanyTenant();
        return Ok(await _modules.CreateLeadAsync(orgId, companyId, request.Name, request.Email, request.Phone, ct));
    }

    [HttpGet("suppliers")]
    public async Task<IActionResult> Suppliers(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.ListSuppliersAsync(orgId, companyId, ct));
    }

    [HttpGet("items")]
    public async Task<IActionResult> Items(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.ListItemsAsync(orgId, companyId, ct));
    }

    [HttpPost("items")]
    public async Task<IActionResult> CreateItem([FromBody] CreateItemRequest request, CancellationToken ct)
    {
        var (orgId, companyId) = RequireCompanyTenant();
        return Ok(await _modules.CreateItemAsync(orgId, companyId, request.Code, request.Name, request.ItemType, request.Price, ct));
    }

    [HttpGet("warehouses")]
    public async Task<IActionResult> Warehouses(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.ListWarehousesAsync(orgId, companyId, ct));
    }

    [HttpPost("warehouses")]
    public async Task<IActionResult> CreateWarehouse([FromBody] CreateWarehouseRequest request, CancellationToken ct)
    {
        var (orgId, companyId) = RequireCompanyTenant();
        return Ok(await _modules.CreateWarehouseAsync(orgId, companyId, request.Code, request.Name, ct));
    }

    [HttpGet("employees")]
    public async Task<IActionResult> Employees(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.ListEmployeesAsync(orgId, companyId, ct));
    }

    [HttpGet("sales-orders")]
    public async Task<IActionResult> SalesOrders(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.ListSalesOrdersAsync(orgId, companyId, ct));
    }

    [HttpGet("purchase-orders")]
    public async Task<IActionResult> PurchaseOrders(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.ListPurchaseOrdersAsync(orgId, companyId, ct));
    }

    [HttpGet("chart-of-accounts")]
    public async Task<IActionResult> ChartOfAccounts(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.ListChartOfAccountsAsync(orgId, companyId, ct));
    }

    [HttpGet("journals")]
    public async Task<IActionResult> Journals(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.ListJournalsAsync(orgId, companyId, ct));
    }

    [HttpGet("tax-codes")]
    public async Task<IActionResult> TaxCodes(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.ListTaxCodesAsync(orgId, companyId, ct));
    }

    [HttpGet("boms")]
    public async Task<IActionResult> Boms(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.ListBomsAsync(orgId, companyId, ct));
    }

    [HttpGet("production-batches")]
    public async Task<IActionResult> ProductionBatches(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.ListProductionBatchesAsync(orgId, companyId, ct));
    }

    [HttpGet("price-lists")]
    public async Task<IActionResult> PriceLists(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.ListPriceListsAsync(orgId, companyId, ct));
    }

    [HttpGet("workflows")]
    public async Task<IActionResult> Workflows(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.ListWorkflowsAsync(orgId, companyId, ct));
    }

    [HttpGet("budgets")]
    public async Task<IActionResult> Budgets(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.ListBudgetsAsync(orgId, companyId, ct));
    }

    [HttpGet("kpis")]
    public async Task<IActionResult> Kpis(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.ListKpisAsync(orgId, companyId, ct));
    }

    [HttpGet("wms-tasks")]
    public async Task<IActionResult> WmsTasks(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.ListWmsTasksAsync(orgId, companyId, ct));
    }

    [HttpGet("industries")]
    public async Task<IActionResult> Industries(CancellationToken ct)
    {
        RequireTenant();
        return Ok(await _modules.ListIndustryTemplatesAsync(ct));
    }

    [HttpGet("companies")]
    public async Task<IActionResult> Companies(CancellationToken ct)
    {
        var (orgId, _) = RequireTenant();
        return Ok(await _modules.ListCompaniesAsync(orgId, ct));
    }

    [HttpGet("forms-summary")]
    public async Task<IActionResult> FormsSummary(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.ListFormsSummaryAsync(orgId, companyId, ct));
    }

    [HttpGet("alerts")]
    public async Task<IActionResult> Alerts(CancellationToken ct)
    {
        var (orgId, companyId) = RequireTenant();
        return Ok(await _modules.ListAlertsAsync(orgId, companyId, ct));
    }
}

public record CreatePartyRequest(string Name, string? Email, string? Phone);
public record CreateItemRequest(string Code, string Name, InventoryItemType ItemType, decimal Price);
public record CreateWarehouseRequest(string Code, string Name);
