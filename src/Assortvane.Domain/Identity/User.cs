using Assortvane.Domain.Common;

namespace Assortvane.Domain.Identity;

public class User() : Entity<Guid>(Guid.NewGuid())
{
    private readonly List<AuthIdentity> _identities = [];

    public IReadOnlyList<AuthIdentity> Identities => _identities.AsReadOnly();

    public AuthIdentity LinkIdentity(string issuer, string subject)
    {
        if (_identities.Any(identity => identity.Issuer == issuer && identity.Subject == subject))
            throw new InvalidOperationException("This identity is already linked.");

        var identity = new AuthIdentity(Id, issuer, subject);
        _identities.Add(identity);
        return identity;
    }
}
