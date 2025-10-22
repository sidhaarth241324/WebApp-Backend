using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebAppBackend.Models;
using WebAppBackend.Models.DTOs;
using WebAppBackend.Repositories;

namespace WebAppBackend.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _userRepository.GetAllUsersAsync();
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);
            if (user == null)
            {
                throw new Exception("User not found.");
            }
            return user;
        }

        public async Task<User> UpdateUserAsync(UserUpdateDto dto)
        {
            var user = await _userRepository.GetUserByIdAsync(dto.Id);
            if (user == null)
            {
                throw new Exception("User not found.");
            }

            // Validate designation
            if (dto.Designation != "Student" && dto.Designation != "Teacher")
            {
                throw new Exception("Designation must be either 'Student' or 'Teacher'.");
            }

            user.Name = dto.Name;
            user.DOB = dto.DOB;
            user.Designation = dto.Designation;

            return await _userRepository.UpdateUserAsync(user);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            return await _userRepository.DeleteUserAsync(id);
        }
    }
}
