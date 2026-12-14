using System.Security.Claims;
using GlobalErp.Application.DependencyInjection;
using GlobalErp.Application.Services.Security;
using GlobalErp.Infrastructure.DependencyInjection;
using GlobalErp.Infrastructure.Security;
using GlobalErp.Infrastructure.Seeding;
using GlobalErp.Web.Components;
using GlobalErp.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddControllers();
builder.Services.AddErpApplication();
builder.Services.AddErpInfrastructure(builder.Configuration);
builder.Services.AddScoped<AppState>();
builder.Services.AddScoped<AuthenticationStateProvider, ErpAuthenticationStateProvider>();
builder.Services.AddHttpClient();
builder.Services.AddCascadingAuthenticationState();

ISigningKeyProvider? signingKeys = null;

builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = "CookieOrJwt";
        options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    })
    .AddPolicyScheme("CookieOrJwt", "Cookie or JWT", options =>
    {
        options.ForwardDefaultSelector = context =>
        {
            var header = context.Request.Headers.Authorization.ToString();
            return header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
                ? JwtBearerDefaults.AuthenticationScheme
                : CookieAuthenticationDefaults.AuthenticationScheme;
        };
    })
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/login";
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(12);
    })
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "GlobalErp",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "GlobalErp",
            IssuerSigningKeyResolver = (_, _, _, _) =>
            {
                var bytes = signingKeys!.GetJwtSigningKeyAsync().GetAwaiter().GetResult();
                return new[] { new SymmetricSecurityKey(bytes) };
            }
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();
signingKeys = app.Services.GetRequiredService<ISigningKeyProvider>();

using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<ErpDbSeeder>();
    await seeder.SeedAsync();
    await signingKeys.GetJwtSigningKeyAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseMiddleware<SecFetchSiteMiddleware>();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapPost("/account/login", async (HttpContext http, IAuthService auth) =>
{
    var form = await http.Request.ReadFormAsync();
    var userName = form["userName"].ToString();
    var password = form["password"].ToString();
    var returnUrl = form["returnUrl"].ToString();

    var result = await auth.LoginAsync(new LoginRequest(userName, password));
    if (result is null)
    {
        var q = string.IsNullOrWhiteSpace(returnUrl)
            ? "/login?error=Invalid%20credentials"
            : $"/login?error=Invalid%20credentials&returnUrl={Uri.EscapeDataString(returnUrl)}";
        return Results.Redirect(q);
    }

    var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, result.UserId.ToString()),
        new(ClaimTypes.Name, userName),
        new("display_name", result.DisplayName),
        new(ClaimTypesExt.OrganizationId, result.OrganizationId?.ToString() ?? string.Empty),
        new(ClaimTypesExt.CompanyId, result.CompanyId?.ToString() ?? string.Empty)
    };
    await http.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)),
        new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = DateTimeOffset.UtcNow.AddHours(12)
        });

    var target = string.IsNullOrWhiteSpace(returnUrl) || !returnUrl.StartsWith('/') ? "/" : returnUrl;
    return Results.Redirect(target);
}).AllowAnonymous().DisableAntiforgery();

app.MapGet("/account/logout", async (HttpContext http) =>
{
    await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/login");
}).AllowAnonymous();

app.MapControllers().RequireAuthorization();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
