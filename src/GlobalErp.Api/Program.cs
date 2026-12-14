using GlobalErp.Application.DependencyInjection;
using GlobalErp.Application.Services.Security;
using GlobalErp.Infrastructure.DependencyInjection;
using GlobalErp.Infrastructure.Security;
using GlobalErp.Infrastructure.Seeding;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Global Enterprise ERP API", Version = "v1" });
});
builder.Services.AddErpApplication();
builder.Services.AddErpInfrastructure(builder.Configuration);

ISigningKeyProvider? signingKeys = null;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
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
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.AllowAnyHeader().AllowAnyMethod().SetIsOriginAllowed(_ => true).AllowCredentials()));

var app = builder.Build();
signingKeys = app.Services.GetRequiredService<ISigningKeyProvider>();

using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<ErpDbSeeder>();
    await seeder.SeedAsync();
    await signingKeys.GetJwtSigningKeyAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<SecFetchSiteMiddleware>();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers().RequireAuthorization();
app.Run();
