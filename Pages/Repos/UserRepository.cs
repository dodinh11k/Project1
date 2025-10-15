using WebApplication2.Models;
using WebApplication2.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
 
namespace WebApplication2.Pages.Repos
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
 
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }
 
        public async Task<int> GetTotalUsersAsync()
        {
            return await _context.Users.CountAsync();
        }
 
        public async Task<List<User>> GetRecentUsersAsync(int count)
        {
            return await _context.Users
                .OrderByDescending(u => u.Createdat)
                .Take(count)
                .ToListAsync();
        }
        public async Task<User?> GetUserByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }
 
 
 
        public async Task<List<User>> GetUsersSortedAsync(string sortColumn, string sortOrder)
        {
            IQueryable<User> query = _context.Users;
 
            switch (sortColumn)
            {
                case "Username":
                    query = sortOrder == "asc" ? query.OrderBy(u => u.Username) : query.OrderByDescending(u => u.Username);
                    break;
                case "Fullname":
                    query = sortOrder == "asc" ? query.OrderBy(u => u.Fullname) : query.OrderByDescending(u => u.Fullname);
                    break;
                case "Email":
                    query = sortOrder == "asc" ? query.OrderBy(u => u.Email) : query.OrderByDescending(u => u.Email);
                    break;
                case "Role":
                    query = sortOrder == "asc" ? query.OrderBy(u => u.Role) : query.OrderByDescending(u => u.Role);
                    break;
                case "Createdat":
                    query = sortOrder == "asc" ? query.OrderBy(u => u.Createdat) : query.OrderByDescending(u => u.Createdat);
                    break;
                default:
                    query = sortOrder == "asc" ? query.OrderBy(u => u.Userid) : query.OrderByDescending(u => u.Userid);
                    break;
            }
 
            return await query.ToListAsync();
        }
        public async Task UpdateUserAsync(User user)
        {
            var userInDb = await _context.Users.FindAsync(user.Userid);
            if (userInDb != null)
            {
                userInDb.Username = user.Username;
                userInDb.Fullname = user.Fullname;
                userInDb.Email = user.Email;
                userInDb.Role = user.Role;
                userInDb.Avatar = user.Avatar;
                // Only update password if provided (already hashed by caller)
                if (!string.IsNullOrEmpty(user.Password))
                {
                    userInDb.Password = user.Password;
                }
                await _context.SaveChangesAsync();
            }
        }
 
        public async Task AddUserAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }
 
        public async Task DeleteUserAsync(int userId)
        {
 
            // Xóa user
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                _context.Users.Remove(user);
            }
            await _context.SaveChangesAsync();
        }
 
        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }
 
 
        // REGISTER/LOGIN
        public bool Exists(string username)
        {
            return _context.Users.Any(u => u.Username == username);
        }
        public void Add(User user)
        {
            _context.Users.Add(user);
        }
        public User? GetUser(string username, string password)
        {
            // 'password' is expected to be a hashed value at this point
            return _context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
        }
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
 
        public string? GetAvatar(string username)
        {
            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            return user?.Avatar;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }
 
        // public SafeUserProfileViewModel? GetSafeUserProfile(int userId)
        // {
        //     var user = _context.Users.FirstOrDefault(u => u.Userid == userId);
 
        //     if (user == null)
        //         return null;
 
        //     // Tính số lượng đánh giá và điểm trung bình
        //     var reviews = _context.Plantreviews.Where(r => r.Userid == userId);
        //     int totalReviews = reviews.Count();
        //     double avgRating = Plant.Count > 0 ? UserReviews.Average(r => r.Rating) ?? 0 : 0
 
        //     return new SafeUserProfileViewModel
        //     {
        //         UserId = user.Userid,
        //         Fullname = user.Fullname ?? "",
        //         Username = user.Username ?? "",
        //         Avatar = user.Avatar ?? "",
        //         Role = user.Role ?? "",
        //         TotalReviews = totalReviews,
        //         AvgRating = Math.Round(avgRating, 2)
        //     };
        // }
    }
}