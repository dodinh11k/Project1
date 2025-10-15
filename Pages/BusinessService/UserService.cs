using WebApplication2.Models;
using WebApplication2.Pages.Repos;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Security.Cryptography;
using System.Text;
 
namespace WebApplication2.Pages.BusinessService
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;
        private readonly ITokenService _tokenService;

        public UserService(IUserRepository userRepository, IEmailService emailService, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _emailService = emailService;
            _tokenService = tokenService;
        }
 
        public async Task<int> GetTotalUsersAsync()
        {
            return await _userRepository.GetTotalUsersAsync();
        }
 
        public async Task<List<User>> GetRecentUsersAsync(int count)
        {
            return await _userRepository.GetRecentUsersAsync(count);
        }
        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _userRepository.GetUserByIdAsync(id);
        }
 
        public async Task UpdateUserAsync(User user)
        {
            await _userRepository.UpdateUserAsync(user);
        }
 
        public async Task<List<User>> GetUsersSortedAsync(string sortColumn, string sortOrder)
        {
            return await _userRepository.GetUsersSortedAsync(sortColumn, sortOrder);
        }
 
        public async Task AddUserAsync(User user)
        {
            await _userRepository.AddUserAsync(user);
        }
 
        public async Task DeleteUserAsync(int id)
        {
            await _userRepository.DeleteUserAsync(id);
        }
 
        public async Task<(bool Success, string Message)> Register(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Username))
                return (false, "Tên tài khoản không được để trống.");
            if (_userRepository.Exists(user.Username))
                return (false, "Tài khoản đã tồn tại.");
            user.Createdat = DateTime.Now;
            user.Role = "User";
            if (!string.IsNullOrEmpty(user.Password))
            {
                user.Password = HashPassword(user.Password);
            }
            _userRepository.Add(user);
            await _userRepository.SaveAsync();
            return (true, "Đăng ký thành công!");
        }
 
 
        // REGISTER/LOGIN
        public async Task<bool> ValidateUserAsync(string username, string password)
        {
            var hashedPassword = HashPassword(password);
            var user = _userRepository.GetUser(username, hashedPassword);
            return user != null;
        }
 
        public async Task<User?> GetUserAsync(string username, string password)
        {
            var hashedPassword = HashPassword(password);
            return _userRepository.GetUser(username, hashedPassword);
        }
 
        public async Task<bool> RegisterUserAsync(User user)
        {
            if (_userRepository.Exists(user.Username))
                return false;
 
            user.Createdat = DateTime.Now;
            user.Role = "user";
            // Ensure password is hashed on registration
            if (!string.IsNullOrEmpty(user.Password))
            {
                user.Password = HashPassword(user.Password);
            }
            _userRepository.Add(user);
            await _userRepository.SaveAsync();
            return true;
        }
 
        public async Task<string?> GetAvatarAsync(string username)
        {
            return _userRepository.GetAvatar(username);
        }

        public async Task<bool> RequestPasswordResetAsync(string email)
        {
            var user = await GetUserByEmailAsync(email);
            if (user == null)
                return false;

            // Generate reset token using TokenService
            var token = await _tokenService.GenerateResetTokenAsync(email);

            // Send email
            return await _emailService.SendPasswordResetEmailAsync(email, token, user.Username);
        }

        public async Task<bool> ResetPasswordAsync(string token, string newPassword)
        {
            // Validate token
            if (!await _tokenService.ValidateTokenAsync(token))
                return false;

            // Get email from token
            var email = await _tokenService.GetEmailByTokenAsync(token);
            if (string.IsNullOrEmpty(email))
                return false;

            // Get user by email
            var user = await GetUserByEmailAsync(email);
            if (user == null)
                return false;

            // Update password
            user.Password = HashPassword(newPassword);

            await _userRepository.UpdateUserAsync(user);
            await _userRepository.SaveAsync();

            // Invalidate token after use
            await _tokenService.InvalidateTokenAsync(token);

            return true;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _userRepository.GetUserByEmailAsync(email);
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}