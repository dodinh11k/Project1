using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication2.Data;
using WebApplication2.Models;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
 
namespace WebApplication2.Pages.Auth
{
    [Authorize]
    public class EditProfileModel : PageModel
    {
        private readonly AppDbContext _context;
 
        public EditProfileModel(AppDbContext context)
        {
            _context = context;
        }
 
        [BindProperty]
 
        public User EditUser { get; set; } = new User();
 
        public string? Message { get; set; }
 
        public async Task<IActionResult> OnGetAsync()
        {
 
            Console.WriteLine($"IsAuthenticated: {User.Identity.IsAuthenticated}");
            Console.WriteLine($"User.Identity.Name: {User.Identity.Name}");
            // Lấy Username từ Claims
            string? username = User.Identity.Name;
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToPage("/Auth/Login");
            }
 
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null)
            {
                return NotFound();
            }
            EditUser = user;
            return Page();
        }
 
        public async Task<IActionResult> OnPostAsync()
        {
            string? username = User.Identity.Name;
            if (string.IsNullOrEmpty(username))
            {
                return RedirectToPage("/Auth/Login");
            }
 
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null)
            {
                return NotFound();
            }
 
            // Chỉ cho sửa các trường sau
            user.Fullname = EditUser.Fullname;
            user.Email = EditUser.Email;
            user.Avatar = EditUser.Avatar;
 
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
 
            Message = "Cập nhật thành công!";
            EditUser = user;
            return Page();
        }
    }
}