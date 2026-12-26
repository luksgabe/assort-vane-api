namespace Assortvane.Infra.Persistence.Mappings;

public class AnalysisMapping : IEntityTypeConfiguration<Analysis>
{
    public void Configure(EntityTypeBuilder<Analysis> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.HasOne<User>().WithMany().HasForeignKey(a => a.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(a => a.Items).WithOne().HasForeignKey(i => i.AnalysisId);
        builder.OwnsOne(a => a.FinalRecommendation, owned =>
        {
            owned.Property(v => v.Text);
            owned.Property(v => v.Provider);
            owned.Property(v => v.Model);
        });
    }
}
