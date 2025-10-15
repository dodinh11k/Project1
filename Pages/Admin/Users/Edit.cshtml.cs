using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;
using WebApplication2.Models;
using WebApplication2.Pages.BusinessService; // Namespace chứa IUserService
 
namespace WebApplication2.Pages.Admin.Users
{
    public class EditModel : PageModel
    {
        private readonly IUserService _userService;
 
        public EditModel(IUserService userService)
        {
            _userService = userService;
        }
 
        [BindProperty]
        public User User { get; set; }
 
        public string Message { get; set; }
 
        public async Task<IActionResult> OnGetAsync(int id)
        {
            User = await _userService.GetUserByIdAsync(id);
            if (User == null)
            {
                Message = "Không tìm thấy tài khoản!";
                return RedirectToPage("/Admin/Users/Index");
            }
            return Page();
        }
 
        public async Task<IActionResult> OnPostAsync(int id)
        {
            var userExists = await _userService.GetUserByIdAsync(id);
            if (userExists == null)
            {
                Message = "Không tìm thấy tài khoản!";
                return Page();
            }
 
            // Gửi object User (đã chứa dữ liệu mới từ form) cho service xử lý cập nhật
            await _userService.UpdateUserAsync(User);
 
            TempData["Message"] = "Đã lưu thay đổi!";
            return RedirectToPage("/Admin/Users/Users");
        }
    }
}