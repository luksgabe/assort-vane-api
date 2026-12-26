namespace Assortvane.Infra.Persistence.Mappings;

public class AuthIdentityMapping : IEntityTypeConfiguration<AuthIdentity>
{
    public void Configure(EntityTypeBuilder<AuthIdentity> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.HasIndex(i => new { i.Issuer, i.Subject }).IsUnique().HasDatabaseName("UX_Identity_Issuer_Subject");
    }
}
