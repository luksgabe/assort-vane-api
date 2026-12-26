using Assortvane.Domain.Analyses;
using Assortvane.Domain.Identity;
using Assortvane.Domain.Products;
using Assortvane.Infra.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Xunit;

namespace Assortvane.Infra.Tests;

public class PostgresFactAttribute : FactAttribute
{
    internal const string ConnectionStringVariable = "ConnectionStrings__Assortvane";

    public PostgresFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(ConnectionStringVariable)))
            Skip = $"Set {ConnectionStringVariable} to a migrated development PostgreSQL database.";
    }
}

public class PersistenceTests
{
    [PostgresFact]
    public async Task SavedAnalysisPreservesReviewedSnapshotAndBelongsToOneUser()
    {
        await using var db = CreateContext();
        await using var transaction = await db.Database.BeginTransactionAsync();

        var owner = new User();
        var otherUser = new User();
        var candidate = new ProductCandidate("Desk lamp", "Lighting");
        var observedAt = DateTimeOffset.Parse("2026-01-01T12:00:00Z");
        var reviewedOffers = new[] { 20m, 30m, 40m }.Select(price =>
            new MarketOfferSnapshot(candidate, "Comparable lamp", price, observedAt, "Shop",
                new Uri("https://example.com/lamp"), "B012345678")).ToArray();

        db.Users.AddRange(owner, otherUser);
        db.Candidates.Add(candidate);
        db.Offers.AddRange(reviewedOffers);
        await db.SaveChangesAsync();

        var terms = new SaleTerms(10m, 0.1m, 2m, 1m, 0.2m);
        var metrics = new AnalysisMetrics(20m, 40m, 30m, 30m, 14m, 0.4667m);
        var recommendation = new Recommendation("Evaluate supplier quotes.", "Test provider", "Test model");
        var analysis = new Analysis(owner, candidate, terms, reviewedOffers);
        analysis.RecordMetrics(candidate.Id, metrics);
        analysis.Complete(recommendation);

        var repository = new AnalysisRepository(db);
        await repository.SaveAsync(analysis, CancellationToken.None);
        db.Offers.Add(new MarketOfferSnapshot(candidate, "New observation", 25m, observedAt.AddDays(1)));
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var reopened = Assert.Single(await repository.ReadAsync(owner.Id, analysis.Id, CancellationToken.None));
        Assert.Equal(analysis.Id, reopened.Id);
        Assert.Equal(owner.Id, reopened.UserId);
        Assert.True(reopened.IsCompleted);
        Assert.Equal(recommendation, reopened.FinalRecommendation);

        var item = Assert.Single(reopened.Items);
        Assert.Equal(candidate.Id, item.CandidateId);
        Assert.Equal(candidate.Name, item.CandidateName);
        Assert.Equal(terms, item.Terms);
        Assert.Equal(metrics, item.Metrics);
        Assert.Equal(reviewedOffers.OrderBy(o => o.Id).Select(OfferValues),
            item.ConfirmedOffers.OrderBy(o => o.Id).Select(OfferValues));

        Assert.Equal(analysis.Id, Assert.Single(await repository.ReadAsync(owner.Id, null, CancellationToken.None)).Id);
        Assert.Empty(await repository.ReadAsync(otherUser.Id, null, CancellationToken.None));
        Assert.Empty(await repository.ReadAsync(otherUser.Id, analysis.Id, CancellationToken.None));
    }

    [PostgresFact]
    public async Task IssuerAndSubjectTogetherMustBeUniqueAcrossUsers()
    {
        await using var db = CreateContext();
        await using var transaction = await db.Database.BeginTransactionAsync();

        var issuer = $"https://example.com/{Guid.NewGuid():N}";
        var otherIssuer = $"{issuer}/other";
        var firstUser = new User();
        firstUser.LinkIdentity(issuer, "account");
        firstUser.LinkIdentity(issuer, "other-account");
        var secondUser = new User();
        secondUser.LinkIdentity(otherIssuer, "account");
        db.Users.AddRange(firstUser, secondUser);
        await db.SaveChangesAsync();

        db.Identities.Add(secondUser.LinkIdentity(issuer, "account"));
        var failure = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());

        var postgresError = Assert.IsType<PostgresException>(failure.InnerException);
        Assert.Equal(PostgresErrorCodes.UniqueViolation, postgresError.SqlState);
        Assert.Equal("UX_Identity_Issuer_Subject", postgresError.ConstraintName);
    }

    private static AssortvaneDbContext CreateContext()
    {
        var connectionString = Environment.GetEnvironmentVariable(PostgresFactAttribute.ConnectionStringVariable);
        var options = new DbContextOptionsBuilder<AssortvaneDbContext>().UseNpgsql(connectionString).Options;
        return new AssortvaneDbContext(options);
    }

    private static object OfferValues(MarketOfferSnapshot offer) =>
        (offer.Id, offer.CandidateId, offer.Title, offer.ListedPrice, offer.ObservedAt,
            offer.Seller, offer.SourceUrl, offer.Asin);
}
