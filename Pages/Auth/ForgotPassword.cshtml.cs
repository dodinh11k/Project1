using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication2.Pages.BusinessService;

namespace WebApplication2.Pages.Auth
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly IUserService _userService;

        public ForgotPasswordModel(IUserService userService)
        {
            _userService = userService;
        }

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [TempData]
        public string Message { get; set; } = string.Empty;

        public bool IsSuccess { get; set; } = false;

        public void OnGet()
        {
            // Check if there's a success message from previous request
            if (!string.IsNullOrEmpty(Message) && Message.Contains("đã được gửi"))
            {
                IsSuccess = true;
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Email))
            {
                Message = "Vui lòng nhập địa chỉ email.";
                return Page();
            }

            try
            {
                var result = await _userService.RequestPasswordResetAsync(Email);
                
                if (result)
                {
                    // Redirect to OTP verification page
                    return RedirectToPage("/Auth/VerifyOTP", new { email = Email });
                }
                else
                {
                    Message = "Không tìm thấy tài khoản với địa chỉ email này. Vui lòng kiểm tra lại email hoặc đăng ký tài khoản mới.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Có lỗi xảy ra khi gửi email: {ex.Message}";
            }

            return Page();
        }
    }
}
