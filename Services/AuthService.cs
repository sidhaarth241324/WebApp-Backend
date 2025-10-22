using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using WebAppBackend.Helpers;
using WebAppBackend.Models;
using WebAppBackend.Models.DTOs;
using WebAppBackend.Repositories;

namespace WebAppBackend.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public AuthService(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<string> RegisterAsync(UserRegisterDto dto)
        {
            // Validate designation
            if (dto.Designation != "Student" && dto.Designation != "Teacher")
            {
                throw new Exception("Designation must be either 'Student' or 'Teacher'.");
            }

            if (await _userRepository.UserExistsAsync(dto.Email))
            {
                throw new Exception("User with this email already exists.");
            }

            var user = new User
            {
                Name = dto.Name,
                DOB = dto.DOB,
                Designation = dto.Designation,
                Email = dto.Email,
                PasswordHash = PasswordHelper.HashPassword(dto.Password)
            };

            await _userRepository.CreateUserAsync(user);
            return JwtHelper.GenerateJwtToken(user, _configuration);
        }

        public async Task<string> LoginAsync(UserLoginDto dto)
        {
            var user = await _userRepository.GetUserByEmailAsync(dto.Email);

            if (user == null || !PasswordHelper.VerifyPassword(dto.Password, user.PasswordHash))
            {
                throw new Exception("Invalid email or password.");
            }

            return JwtHelper.GenerateJwtToken(user, _configuration);
        }
    }
}
