using System.Threading.Tasks;
using WebAppBackend.Models.DTOs;

namespace WebAppBackend.Services
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(UserRegisterDto dto);
        Task<string> LoginAsync(UserLoginDto dto);
    }
}
