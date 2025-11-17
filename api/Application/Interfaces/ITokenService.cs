using api.Core.Models;

namespace api.Application.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(AppUser user, List<string> roles);
    }
}
