using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;
 
namespace WebApplication2.Pages.Admin.Statistics
{
     [Authorize(Roles = "Admin")]
    public class UsersModel : PageModel
    {
        private readonly AppDbContext _context;
 
        public UsersModel(AppDbContext context)
        {
            _context = context;
        }
 
        public int TotalUsers { get; set; }
        public List<RoleStat> UsersByRole { get; set; } = new();
        public List<UserContribution> TopContributors { get; set; } = new();
 
        public async Task OnGetAsync()
        {
            // Tổng số tài khoản
            TotalUsers = await _context.Users.CountAsync();
 
            // Số lượng theo quyền
            UsersByRole = await _context.Users
                .GroupBy(u => u.Role)
                .Select(g => new RoleStat
                {
                    Role = g.Key ?? "Không xác định",
                    Count = g.Count()
                }).ToListAsync();
        }
 
        public class RoleStat
        {
            public string Role { get; set; } = "";
            public int Count { get; set; }
        }
 
        public class UserContribution
        {
            public string Username { get; set; } = "";
            public string Fullname { get; set; } = "";
            public string Email { get; set; } = "";
            public int PlantCount { get; set; }
        }
    }
}