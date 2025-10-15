using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication2.Models;
using WebApplication2.Pages.BusinessService;
 
namespace WebApplication2.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly IUserService _userService;
 
        public LoginModel(IUserService userService) => _userService = userService;
 
        [BindProperty]
        public string Username { get; set; }
 
        [BindProperty]
        public string Password { get; set; }
 
 
        [TempData]
        public string Message { get; set; }  // Biến TempData để truyền thông báo
 
        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userService.GetUserAsync(Username, Password);
 
            if (user == null)
            {
                Message = "Sai tài khoản hoặc mật khẩu.";
                return Page();
            }
 
            try
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim("Fullname", user.Fullname ?? ""),
                    new Claim(ClaimTypes.Role, user.Role ?? "user"),
                    new Claim("UserId", user.Userid.ToString()),
                    new Claim("Avatar", user.Avatar ?? "")
                };
 
                var claimsIdentity = new ClaimsIdentity(claims, "MyCookieAuth");
 
                await HttpContext.SignInAsync("MyCookieAuth", new ClaimsPrincipal(claimsIdentity),
                    new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddHours(1)
                    });
 
                // Gán thông báo vào TempData
                Message = $"Chào mừng trở lại.";
 
            }
            catch (Exception ex)
            {
                Message = "Lỗi đăng nhập: " + ex.Message;
                return Page();
            }
 
            return RedirectToPage("/Index");
        }
    }
}
 