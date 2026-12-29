namespace Assortvane.Infra.Persistence;

public static class AmazonDemo
{
    public static Task SeedAsync(AssortvaneDbContext db) =>
        db.Database.CreateExecutionStrategy().ExecuteAsync(() => SeedInTransactionAsync(db));

    private static async Task SeedInTransactionAsync(AssortvaneDbContext db)
    {
        db.ChangeTracker.Clear();
        await using var transaction = await db.Database.BeginTransactionAsync();
        await db.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(524091)");
        await AddAsync(db, "Demo insulated bottle", "Kitchen", "DEMO000001", [39m, 42m, 45m]);
        await AddAsync(db, "Demo desk lamp", "Office", "DEMO000002", [70m, 79m, 82m, 90m]);
        await AddAsync(db, "Demo travel pouch", "Travel", "DEMO000003", [20m, 24m]);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private static async Task AddAsync(AssortvaneDbContext db, string name, string category,
        string asin, decimal[] prices)
    {
        if (await db.Candidates.AnyAsync(c => c.Asin == asin && c.Marketplace == "Amazon"))
            return;

        var candidate = new ProductCandidate(name, category, asin: asin);
        db.Candidates.Add(candidate);
        db.Offers.AddRange(prices.Select((price, index) => new MarketOfferSnapshot(
            candidate, name, price, DateTimeOffset.UtcNow, $"Simulated seller {index + 1}", asin: asin)));
    }
}
