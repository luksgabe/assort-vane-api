using Assortvane.Domain.Common;

namespace Assortvane.Domain.Products;

public class ProductCandidate : Entity<Guid>
{
    public ProductCandidate(string name, string category, string marketplace = "Amazon",
        string? asin = null, string? ean = null) : base(Guid.NewGuid())
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(category);
        ArgumentException.ThrowIfNullOrWhiteSpace(marketplace);

        Name = name.Trim();
        Category = category.Trim();
        Marketplace = marketplace.Trim();
        Asin = string.IsNullOrWhiteSpace(asin) ? null : asin.Trim();
        Ean = string.IsNullOrWhiteSpace(ean) ? null : ean.Trim();
    }

    public string Name { get; private set; }
    public string Category { get; private set; }
    public string Marketplace { get; private set; }
    public string? Asin { get; private set; }
    public string? Ean { get; private set; }
}
