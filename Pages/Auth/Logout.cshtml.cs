using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
 
namespace WebApplication2.Pages.Auth
{
    public class LogoutModel : PageModel
    {
        [TempData]
        public string Message { get; set; }  // Thông báo dùng TempData
 
        public async Task<IActionResult> OnGetAsync()
        {
            await HttpContext.SignOutAsync("MyCookieAuth");
            Message = "Đăng xuất thành công!";
            return RedirectToPage("/Auth/Login");
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await HttpContext.SignOutAsync("MyCookieAuth");
            Message = "Đăng xuất thành công!";
            return RedirectToPage("/Auth/Login");
        }
    }
}