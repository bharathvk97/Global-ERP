using GlobalErp.Domain.Enums;

namespace GlobalErp.Application.Services.Modules;

public interface IModuleQueryService
{
    Task<object> GetDashboardAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default);
    Task<IReadOnlyList<object>> ListCustomersAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default);
    Task<IReadOnlyList<object>> ListSuppliersAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default);
    Task<IReadOnlyList<object>> ListItemsAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default);
    Task<IReadOnlyList<object>> ListEmployeesAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default);
    Task<IReadOnlyList<object>> ListSalesOrdersAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default);
    Task<IReadOnlyList<object>> ListPurchaseOrdersAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default);
    Task<IReadOnlyList<object>> ListIndustryTemplatesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<object>> ListCompaniesAsync(Guid organizationId, CancellationToken ct = default);
    Task<IReadOnlyList<object>> ListFormsSummaryAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default);
    Task<IReadOnlyList<object>> ListAlertsAsync(Guid organizationId, Guid? companyId, CancellationToken ct = default);
    Task<object> CreateCustomerAsync(Guid organizationId, Guid companyId, string name, string? email, string? phone, CancellationToken ct = default);
    Task<object> CreateItemAsync(Guid organizationId, Guid companyId, string code, string name, InventoryItemType type, decimal price, CancellationToken ct = default);
}
