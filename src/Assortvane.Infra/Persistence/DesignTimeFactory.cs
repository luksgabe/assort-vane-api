using Microsoft.EntityFrameworkCore.Design;

namespace Assortvane.Infra.Persistence;

public class DesignTimeFactory : IDesignTimeDbContextFactory<AssortvaneDbContext>
{
    public AssortvaneDbContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__Assortvane");
        return new(new DbContextOptionsBuilder<AssortvaneDbContext>().UseNpgsql(connection).Options);
    }
}
