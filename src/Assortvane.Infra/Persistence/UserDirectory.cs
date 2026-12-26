using Npgsql;

namespace Assortvane.Infra.Persistence;

public class UserDirectory(AssortvaneDbContext db) : IUserDirectory
{
    public async Task<User> ResolveAsync(string issuer, string subject, CancellationToken ct)
    {
        var users = db.Users.Where(u => u.Identities.Any(i => i.Issuer == issuer && i.Subject == subject));
        var existing = await users.SingleOrDefaultAsync(ct);
        if (existing != null)
            return existing;

        var user = new User();
        var identity = user.LinkIdentity(issuer, subject);
        db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync(ct);
            return user;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "UX_Identity_Issuer_Subject" })
        {
            db.Entry(identity).State = EntityState.Detached;
            db.Entry(user).State = EntityState.Detached;
            return await users.SingleAsync(ct);
        }
    }
}
