using SmartMed.Application.Common.Models;

namespace SmartMed.Application.Common.Interfaces
{
    public interface IJwtService
    {
        JwtTokenResult GenerateToken(string userId, string email, string role, string fullName);
    }

}
