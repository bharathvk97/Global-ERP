using System.Security.Claims;
using GlobalErp.Application.Services.Security;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server;

namespace GlobalErp.Web.Services;

/// <summary>
/// Uses Blazor Server's built-in circuit auth (cookie → host) and keeps <see cref="AppState"/> in sync.
/// </summary>
public class ErpAuthenticationStateProvider : ServerAuthenticationStateProvider
{
    private readonly AppState _state;

    public ErpAuthenticationStateProvider(AppState state) => _state = state;

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var authState = await base.GetAuthenticationStateAsync();
        if (authState.User.Identity?.IsAuthenticated == true)
            HydrateAppState(authState.User);
        return authState;
    }

    public void NotifyStateChanged() =>
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());

    private void HydrateAppState(ClaimsPrincipal user)
    {
        var org = user.FindFirst(ClaimTypesExt.OrganizationId)?.Value
                  ?? user.FindFirst("org_id")?.Value;
        var company = user.FindFirst(ClaimTypesExt.CompanyId)?.Value
                      ?? user.FindFirst("company_id")?.Value;
        var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? user.FindFirst("sub")?.Value;

        if (Guid.TryParse(org, out var orgId)) _state.OrganizationId = orgId;
        if (Guid.TryParse(company, out var companyId)) _state.CompanyId = companyId;
        if (Guid.TryParse(userId, out var uid)) _state.UserId = uid;
        _state.DisplayName = user.FindFirst("display_name")?.Value ?? user.Identity?.Name;
    }
}
