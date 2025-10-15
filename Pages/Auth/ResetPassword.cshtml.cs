using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication2.Pages.BusinessService;
using System.Security.Cryptography;
using System.Text;

namespace WebApplication2.Pages.Auth
{
    public class ResetPasswordModel : PageModel
    {
        private readonly IUserService _userService;

        public ResetPasswordModel(IUserService userService)
        {
            _userService = userService;
        }

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string NewPassword { get; set; } = string.Empty;

        [BindProperty]
        public string ConfirmPassword { get; set; } = string.Empty;

        [TempData]
        public string Message { get; set; } = string.Empty;

        public bool IsValidEmail { get; set; } = false;
        public bool IsSuccess { get; set; } = false;

        public async Task<IActionResult> OnGetAsync(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                Message = "Email không hợp lệ.";
                return Page();
            }

            Email = email;
            
            // Check if email exists
            try
            {
                var user = await _userService.GetUserByEmailAsync(email);
                IsValidEmail = user != null;
                if (!IsValidEmail)
                {
                    Message = "Email không tồn tại trong hệ thống.";
                }
            }
            catch
            {
                Message = "Có lỗi xảy ra khi xác thực email.";
                IsValidEmail = false;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(NewPassword))
            {
                Message = "Vui lòng nhập mật khẩu mới.";
                return Page();
            }

            if (NewPassword.Length < 6)
            {
                Message = "Mật khẩu phải có ít nhất 6 ký tự.";
                return Page();
            }

            if (NewPassword != ConfirmPassword)
            {
                Message = "Mật khẩu xác nhận không khớp.";
                return Page();
            }

            try
            {
                // Get user by email
                var user = await _userService.GetUserByEmailAsync(Email);
                if (user == null)
                {
                    Message = "Email không tồn tại trong hệ thống.";
                    return Page();
                }

                // Update password directly
                user.Password = HashPassword(NewPassword);
                await _userService.UpdateUserAsync(user);

                Message = "Mật khẩu đã được đặt lại thành công! Bạn có thể đăng nhập với mật khẩu mới.";
                IsSuccess = true;
            }
            catch (Exception ex)
            {
                Message = $"Có lỗi xảy ra khi đặt lại mật khẩu: {ex.Message}";
            }

            return Page();
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}
