using Assortvane.Domain.Common;

namespace Assortvane.Domain.Identity;

public class AuthIdentity : Entity<Guid>
{
    internal AuthIdentity(Guid userId, string issuer, string subject) : base(Guid.NewGuid())
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(issuer);
        ArgumentException.ThrowIfNullOrWhiteSpace(subject);
        UserId = userId;
        Issuer = issuer;
        Subject = subject;
    }

    public Guid UserId { get; private set; }
    public string Issuer { get; private set; }
    public string Subject { get; private set; }
}
