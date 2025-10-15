using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;
using WebApplication2.Data;
 
namespace WebApplication2.Pages.Admin
{
    public class UsersModel : PageModel
    {
        private readonly AppDbContext _context;
        public List<User> Users { get; set; } = new();
        public string SortColumn { get; set; }
        public string SortOrder { get; set; }
 
        public UsersModel(AppDbContext context)
        {
            _context = context;
        }
 
        // Dùng duy nhất phương thức này cho mọi trường hợp (có hoặc không truyền sortColumn/sortOrder)
        public async Task OnGetAsync(string sortColumn, string sortOrder)
        {
            SortColumn = string.IsNullOrEmpty(sortColumn) ? "Userid" : sortColumn;
            SortOrder = string.IsNullOrEmpty(sortOrder) ? "asc" : sortOrder;
 
            IQueryable<User> query = _context.Users;
 
            // Sắp xếp theo cột được chọn
            switch (SortColumn)
            {
                case "Username":
                    query = SortOrder == "asc" ? query.OrderBy(u => u.Username) : query.OrderByDescending(u => u.Username);
                    break;
                case "Fullname":
                    query = SortOrder == "asc" ? query.OrderBy(u => u.Fullname) : query.OrderByDescending(u => u.Fullname);
                    break;
                case "Email":
                    query = SortOrder == "asc" ? query.OrderBy(u => u.Email) : query.OrderByDescending(u => u.Email);
                    break;
                case "Role":
                    query = SortOrder == "asc" ? query.OrderBy(u => u.Role) : query.OrderByDescending(u => u.Role);
                    break;
                case "Createdat":
                    query = SortOrder == "asc" ? query.OrderBy(u => u.Createdat) : query.OrderByDescending(u => u.Createdat);
                    break;
                default: // Userid
                    query = SortOrder == "asc" ? query.OrderBy(u => u.Userid) : query.OrderByDescending(u => u.Userid);
                    break;
            }
 
            Users = await query.ToListAsync();
        }
    }
}