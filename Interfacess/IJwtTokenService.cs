using WebApplication1.Models;
using System.Threading.Tasks;
namespace WebApplication1.Interfacess
{
    public interface IJwtTokenService
    {
        Task<string> GenerateJwtToken(Emplyee emplyee);
        Task<string> GenerateRefreshToken(Emplyee emplyee);
        Task<(bool, string)> RefreshAccessToken(string token);
    }
}
