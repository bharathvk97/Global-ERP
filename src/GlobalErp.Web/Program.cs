using GlobalErp.Application.DependencyInjection;
using GlobalErp.Application.Services.Security;
using GlobalErp.Infrastructure.DependencyInjection;
using GlobalErp.Infrastructure.Security;
using GlobalErp.Infrastructure.Seeding;
using GlobalErp.Web.Components;
using GlobalErp.Web.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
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
app.MapControllers().RequireAuthorization();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
