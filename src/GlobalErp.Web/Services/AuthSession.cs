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

        Hydrate(state, auth.User);

        if (!state.OrganizationId.HasValue)
        {
            // Authenticated but missing tenant claims — send back to login instead of throwing on menus.
            nav.NavigateTo("/login?error=Missing%20organization%20context", forceLoad: true);
            return false;
        }

        return true;
    }

    public static void Hydrate(AppState state, ClaimsPrincipal user)
    {
        var org = user.FindFirst(ClaimTypesExt.OrganizationId)?.Value
                  ?? user.FindFirst("org_id")?.Value;
        var company = user.FindFirst(ClaimTypesExt.CompanyId)?.Value
                      ?? user.FindFirst("company_id")?.Value;
        var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? user.FindFirst("sub")?.Value;

        if (Guid.TryParse(org, out var orgId)) state.OrganizationId = orgId;
        if (Guid.TryParse(company, out var companyId)) state.CompanyId = companyId;
        if (Guid.TryParse(userId, out var uid)) state.UserId = uid;
        state.DisplayName = user.FindFirst("display_name")?.Value ?? user.Identity?.Name;
    }
}
