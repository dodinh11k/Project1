using WebApplication2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
 
namespace WebApplication2.Pages.Repos
{
    public interface IUserRepository
    {
        Task<int> GetTotalUsersAsync();
        Task<List<User>> GetRecentUsersAsync(int count);
        Task<User?> GetUserByIdAsync(int id);
        Task UpdateUserAsync(User user);
        Task<List<User>> GetUsersSortedAsync(string sortColumn, string sortOrder);
        Task AddUserAsync(User user);
        Task DeleteUserAsync(int id);
        Task<List<User>> GetAllAsync();
 
 
        // REGISTER/LOGIN
        bool Exists(string username);
        void Add(User user);
        Task SaveAsync();
        User? GetUser(string username, string password);
        string? GetAvatar(string username);

        // Password Reset
        Task<User?> GetUserByEmailAsync(string email);
 
 
 
    }
}