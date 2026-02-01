using Microsoft.AspNetCore.Identity;

namespace CodePulse.API.Reposotories.Interface
{
    public interface ITokenRepository
    {
        string CreateJwtToken(IdentityUser user, List<string> roles);
    }
}
