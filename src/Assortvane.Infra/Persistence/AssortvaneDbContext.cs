namespace Assortvane.Infra.Persistence;

public class AssortvaneDbContext(DbContextOptions<AssortvaneDbContext> options) : DbContext(options)
{
    public DbSet<ProductCandidate> Candidates => Set<ProductCandidate>();
    public DbSet<MarketOfferSnapshot> Offers => Set<MarketOfferSnapshot>();
    public DbSet<Analysis> Analyses => Set<Analysis>();
    public DbSet<User> Users => Set<User>();
    public DbSet<AuthIdentity> Identities => Set<AuthIdentity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AssortvaneDbContext).Assembly);
}
