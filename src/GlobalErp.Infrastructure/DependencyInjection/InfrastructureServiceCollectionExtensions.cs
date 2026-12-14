using GlobalErp.Application.Services.Ai;
using GlobalErp.Application.Services.Metadata;
using GlobalErp.Application.Services.Modules;
using GlobalErp.Application.Services.Notifications;
using GlobalErp.Application.Services.Security;
using GlobalErp.Infrastructure.Persistence;
using GlobalErp.Infrastructure.Seeding;
using GlobalErp.Infrastructure.Services.Ai;
using GlobalErp.Infrastructure.Services.Metadata;
using GlobalErp.Infrastructure.Services.Modules;
using GlobalErp.Infrastructure.Services.Notifications;
using GlobalErp.Infrastructure.Services.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GlobalErp.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddErpInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var provider = configuration.GetValue<string>("Database:Provider") ?? "Sqlite";
        var connectionString = configuration.GetConnectionString("ErpDatabase")
            ?? "Data Source=globalerp.db";

        void ConfigureDb(DbContextOptionsBuilder options)
        {
            if (string.Equals(provider, "SqlServer", StringComparison.OrdinalIgnoreCase))
            {
                options.UseSqlServer(connectionString, sql => sql.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery));
            }
            else
            {
                options.UseSqlite(connectionString, sql => sql.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery));
            }
        }

        // Transient DbContext: Blazor Server parent/child components can query in parallel
        // without sharing one scoped context instance across services.
        services.AddDbContextFactory<ErpDbContext>(ConfigureDb);
        services.AddDbContext<ErpDbContext>(ConfigureDb, contextLifetime: ServiceLifetime.Transient);

        services.AddHttpContextAccessor();
        services.AddSingleton<ISigningKeyProvider, SigningKeyProvider>();
        services.AddScoped<ITenantContext, TenantContext>();
        services.AddScoped<IFormBuilderService, FormBuilderService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IModuleQueryService, ModuleQueryService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IUserInstructionService, UserInstructionService>();
        services.AddScoped<IAiAgentService, AiAgentService>();
        services.AddScoped<ErpDbSeeder>();
        return services;
    }
}
