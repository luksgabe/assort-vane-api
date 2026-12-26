namespace Assortvane.Infra.Persistence;

public class AnalysisRepository(AssortvaneDbContext db) : IAnalysisRepository
{
    public async Task SaveAsync(Analysis analysis, CancellationToken ct)
    {
        db.Analyses.Add(analysis);
        await db.SaveChangesAsync(ct);
    }

    public Task<List<Analysis>> ReadAsync(Guid userId, Guid? analysisId, CancellationToken ct)
    {
        var query = db.Analyses.AsNoTracking().Where(a => a.UserId == userId);
        if (analysisId.HasValue)
            query = query.Where(a => a.Id == analysisId.Value);

        return query.Include(a => a.Items).ThenInclude(i => i.ConfirmedOffers)
            .AsSplitQuery().OrderByDescending(a => a.CreatedAt).ToListAsync(ct);
    }
}
