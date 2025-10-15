using WebApplication2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
 
namespace WebApplication2.Pages.BusinessService
{
    public interface IUserService
    {
 
        Task<User?> GetUserByIdAsync(int id);
        Task<List<User>> GetUsersSortedAsync(string sortColumn, string sortOrder);
 
        // REGISTER/LOGIN
        Task<(bool Success, string Message)> Register(User user);
        Task<bool> ValidateUserAsync(string username, string password);
        Task<User?> GetUserAsync(string username, string password);
        Task<bool> RegisterUserAsync(User user);
        Task<string?> GetAvatarAsync(string username);
 
 
        // CRUD
        Task UpdateUserAsync(User user);
        Task AddUserAsync(User user);
        Task DeleteUserAsync(int id);
 
        // Dashboard
        Task<int> GetTotalUsersAsync();
        Task<List<User>> GetRecentUsersAsync(int count);

        // Password Reset
        Task<bool> RequestPasswordResetAsync(string email);
        Task<bool> ResetPasswordAsync(string token, string newPassword);
        Task<User?> GetUserByEmailAsync(string email);
    }
}