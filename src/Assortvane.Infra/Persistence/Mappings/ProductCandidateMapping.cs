namespace Assortvane.Infra.Persistence.Mappings;

public class ProductCandidateMapping : IEntityTypeConfiguration<ProductCandidate>
{
    public void Configure(EntityTypeBuilder<ProductCandidate> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(p => p.Name).IsRequired();
    }
}
