namespace Assortvane.Infra.Persistence.Mappings;

public class MarketOfferSnapshotMapping : IEntityTypeConfiguration<MarketOfferSnapshot>
{
    public void Configure(EntityTypeBuilder<MarketOfferSnapshot> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.HasOne<ProductCandidate>().WithMany().HasForeignKey(o => o.CandidateId).OnDelete(DeleteBehavior.Restrict);
    }
}
