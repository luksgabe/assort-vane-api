using Assortvane.Application.Contracts;
using Assortvane.Domain.Identity;

namespace Assortvane.Api.Identity;

public class CurrentUser(IHttpContextAccessor accessor, IUserDirectory directory) : ICurrentUser
{
    public Task<User> ResolveAsync(CancellationToken ct)
    {
        var principal = accessor.HttpContext?.User;
        var issuer = principal?.FindFirst("iss")?.Value;
        var subject = principal?.FindFirst("sub")?.Value;
        if (principal?.Identity?.IsAuthenticated != true ||
            string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(subject))
            throw new UnauthorizedAccessException();

        return directory.ResolveAsync(issuer, subject, ct);
    }
}
