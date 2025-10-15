using WebApplication2.Models;
using WebApplication2.Pages.Repos;
using System.Collections.Generic;
using System.Threading.Tasks;
 
namespace WebApplication2.Pages.BusinessService
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
 
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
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
            _userRepository.Add(user);
            await _userRepository.SaveAsync();
            return (true, "Đăng ký thành công!");
        }
 
 
        // REGISTER/LOGIN
        public async Task<bool> ValidateUserAsync(string username, string password)
        {
            var user = _userRepository.GetUser(username, password);
            return user != null;
        }
 
        public async Task<User?> GetUserAsync(string username, string password)
        {
            return _userRepository.GetUser(username, password);
        }
 
        public async Task<bool> RegisterUserAsync(User user)
        {
            if (_userRepository.Exists(user.Username))
                return false;
 
            user.Createdat = DateTime.Now;
            user.Role = "user";
            _userRepository.Add(user);
            await _userRepository.SaveAsync();
            return true;
        }
 
        public async Task<string?> GetAvatarAsync(string username)
        {
            return _userRepository.GetAvatar(username);
        }
    }
}