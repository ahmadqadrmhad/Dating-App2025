using DatingAppApi.Entites;

namespace DatingAppApi.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(AppUser user);
    }
}