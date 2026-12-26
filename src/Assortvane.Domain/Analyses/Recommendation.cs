namespace Assortvane.Domain.Analyses;

public record Recommendation
{
    public Recommendation(string text, string? provider = null, string? model = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        if (provider != null || model != null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(provider);
            ArgumentException.ThrowIfNullOrWhiteSpace(model);
        }

        Text = text;
        Provider = provider;
        Model = model;
    }

    public string Text { get; }
    public string? Provider { get; }
    public string? Model { get; }
}
