namespace Assortvane.Infra.Persistence.Mappings;

public class AnalysisItemMapping : IEntityTypeConfiguration<AnalysisItem>
{
    public void Configure(EntityTypeBuilder<AnalysisItem> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.HasIndex(i => new { i.AnalysisId, i.CandidateId }).IsUnique();
        builder.HasOne<ProductCandidate>().WithMany().HasForeignKey(i => i.CandidateId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(i => i.ConfirmedOffers).WithMany().UsingEntity<Dictionary<string, object>>("ReviewedOffers",
            right => right.HasOne<MarketOfferSnapshot>().WithMany().OnDelete(DeleteBehavior.Restrict),
            left => left.HasOne<AnalysisItem>().WithMany());
        builder.OwnsOne(i => i.Terms, owned =>
        {
            owned.Property(v => v.UnitCost);
            owned.Property(v => v.CommissionRate);
            owned.Property(v => v.LogisticsCost);
            owned.Property(v => v.OtherCosts);
            owned.Property(v => v.TargetMargin);
        });
        builder.OwnsOne(i => i.Metrics, owned =>
        {
            owned.Property(v => v.MinimumPrice);
            owned.Property(v => v.MaximumPrice);
            owned.Property(v => v.AveragePrice);
            owned.Property(v => v.MedianPrice);
            owned.Property(v => v.ContributionMargin);
            owned.Property(v => v.ContributionMarginRate);
        });
    }
}
