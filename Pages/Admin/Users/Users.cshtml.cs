using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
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

        // AJAX filter cho Users
        public async Task<PartialViewResult> OnGetFilterAsync(string? keyword, string? role, DateTime? fromDate, DateTime? toDate)
        {
            var q = _context.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var k = keyword.Trim().ToLower();
                q = q.Where(u =>
                    (u.Username != null && EF.Functions.ILike(u.Username, $"%{k}%")) ||
                    (u.Fullname != null && EF.Functions.ILike(u.Fullname, $"%{k}%")) ||
                    (u.Email != null && EF.Functions.ILike(u.Email, $"%{k}%"))
                );
            }

            if (!string.IsNullOrWhiteSpace(role))
            {
                q = q.Where(u => u.Role == role);
            }

            if (fromDate.HasValue)
            {
                var d = fromDate.Value.Date;
                q = q.Where(u => u.Createdat.HasValue && u.Createdat.Value.Date >= d);
            }

            if (toDate.HasValue)
            {
                var d = toDate.Value.Date;
                q = q.Where(u => u.Createdat.HasValue && u.Createdat.Value.Date <= d);
            }

            var list = await q.OrderByDescending(u => u.Createdat).ToListAsync();
            return Partial("_UsersTable", list);
        }
    }
}