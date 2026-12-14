namespace GlobalErp.Web.Services;

public class AppState
{
    public Guid? OrganizationId { get; set; }
    public Guid? CompanyId { get; set; }
    public Guid? UserId { get; set; }
    public string? DisplayName { get; set; }
    public string? Token { get; set; }
    public bool IsAuthenticated => UserId.HasValue && OrganizationId.HasValue;

    public void Clear()
    {
        OrganizationId = null;
        CompanyId = null;
        UserId = null;
        DisplayName = null;
        Token = null;
    }
}
