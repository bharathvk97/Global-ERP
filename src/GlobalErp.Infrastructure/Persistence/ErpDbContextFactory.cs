using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GlobalErp.Infrastructure.Persistence;

/// <summary>
/// Design-time factory used by `dotnet ef`. Must match the runtime SQL Server provider
/// so migrations are generated with SQL Server types (not SQLite TEXT/BLOB).
/// </summary>
public class ErpDbContextFactory : IDesignTimeDbContextFactory<ErpDbContext>
{
    public ErpDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ERP_CONNECTION")
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=GlobalErp;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true";

        var options = new DbContextOptionsBuilder<ErpDbContext>()
            .UseSqlServer(connectionString, sql => sql.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery))
            .Options;
        return new ErpDbContext(options);
    }
}
