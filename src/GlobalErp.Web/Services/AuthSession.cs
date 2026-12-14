using System.Security.Claims;
using GlobalErp.Application.Services.Security;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace GlobalErp.Web.Services;

public static class AuthSession
{
    public static async Task<bool> SyncAsync(
        AuthenticationStateProvider authState,
        AppState state,
        NavigationManager nav)
    {
        var auth = await authState.GetAuthenticationStateAsync();
        if (auth.User.Identity?.IsAuthenticated != true)
        {
            nav.NavigateTo("/login", forceLoad: true);
            return false;
        }

        var org = auth.User.FindFirst(ClaimTypesExt.OrganizationId)?.Value;
        var company = auth.User.FindFirst(ClaimTypesExt.CompanyId)?.Value;
        var userId = auth.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (Guid.TryParse(org, out var orgId)) state.OrganizationId = orgId;
        if (Guid.TryParse(company, out var companyId)) state.CompanyId = companyId;
        if (Guid.TryParse(userId, out var uid)) state.UserId = uid;
        state.DisplayName = auth.User.FindFirst("display_name")?.Value ?? auth.User.Identity?.Name;
        return state.OrganizationId.HasValue;
    }
}
