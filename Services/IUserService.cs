using System.Collections.Generic;
using System.Threading.Tasks;
using WebAppBackend.Models;
using WebAppBackend.Models.DTOs;

namespace WebAppBackend.Services
{
    public interface IUserService
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User> GetUserByIdAsync(int id);
        Task<User> UpdateUserAsync(UserUpdateDto dto);
        Task<bool> DeleteUserAsync(int id);
    }
}
