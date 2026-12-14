using System.Security.Claims;
using GlobalErp.Application.Services.Security;
using Microsoft.AspNetCore.Components.Authorization;

namespace GlobalErp.Web.Services;

public class ErpAuthenticationStateProvider : AuthenticationStateProvider
{
    private readonly AppState _state;

    public ErpAuthenticationStateProvider(AppState state) => _state = state;

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        if (!_state.IsAuthenticated || _state.UserId is null || _state.OrganizationId is null)
        {
            return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())));
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, _state.UserId.Value.ToString()),
            new(ClaimTypes.Name, _state.DisplayName ?? "user"),
            new("display_name", _state.DisplayName ?? string.Empty),
            new(ClaimTypesExt.OrganizationId, _state.OrganizationId.Value.ToString()),
            new(ClaimTypesExt.CompanyId, _state.CompanyId?.ToString() ?? string.Empty)
        };
        if (!string.IsNullOrWhiteSpace(_state.Token))
            claims.Add(new Claim("access_token", _state.Token));

        var identity = new ClaimsIdentity(claims, authenticationType: "ErpAuth");
        return Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity)));
    }

    public void NotifyStateChanged() =>
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
}
