using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;
using WebApplication2.Models;
using WebApplication2.Pages.BusinessService;
 
namespace WebApplication2.Pages.Admin.Users
{
    public class UserDeleteModel : PageModel
    {
        private readonly IUserService _userService;
 
        public UserDeleteModel(IUserService userService)
        {
            _userService = userService;
        }
 
        public User User { get; set; }
        public string Message { get; set; }
 
       
        public async Task<IActionResult> OnGetAsync(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                TempData["Message"] = "Không tìm thấy tài khoản!";
                return RedirectToPage("/Admin/Users/Users");
            }
 
            // Xóa plants liên quan nếu cần
            await _userService.DeleteUserAsync(id); // Đảm bảo service xử lý xóa liên quan
 
            TempData["Message"] = $"Đã xóa tài khoản '{user.Username}' thành công!";
            return RedirectToPage("/Admin/Users/Users");
        }
 
        // Thực hiện xóa khi xác nhận
        public async Task<IActionResult> OnPostAsync(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                TempData["Message"] = "Không tìm thấy tài khoản!";
                return RedirectToPage("/Admin/Users/Users");
            }
 
            await _userService.DeleteUserAsync(id);
            TempData["Message"] = $"Đã xóa tài khoản '{user.Username}' thành công!";
            return RedirectToPage("/Admin/Users/Users");
        }
    }
}