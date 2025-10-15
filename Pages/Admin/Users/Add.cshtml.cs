using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Linq;
using WebApplication2.Models;
using WebApplication2.Data;
 
 
namespace WebApplication2.Pages.Admin.Users
{
    public class UsersAddModel : PageModel
    {
        private readonly AppDbContext _context;
 
        public UsersAddModel(AppDbContext context)
        {
            _context = context;
        }
 
        [BindProperty]
        public User User { get; set; } = new User();
 
        public string Message { get; set; }
 
        public void OnGet()
        {
            // Khi vào trang thêm, không cần làm gì
        }
 
        public IActionResult OnPost()
        {
            // Kiểm tra hợp lệ
            if (!ModelState.IsValid)
            {
                Message = "Vui lòng nhập đầy đủ thông tin hợp lệ!";
                return Page();
            }
 
            // Kiểm tra trùng username
            if (_context.Users.Any(u => u.Username == User.Username))
            {
                Message = "Tên tài khoản đã tồn tại!";
                return Page();
            }
 
            // Thêm thông tin tài khoản
            User.Createdat = DateTime.Now;
            _context.Users.Add(User);
            _context.SaveChanges();
 
            TempData["Message"] = "Thêm tài khoản thành công!";
            // Chuyển về danh sách sau khi thêm
            return RedirectToPage("/Admin/Users/Users");
        }
    }
}
 