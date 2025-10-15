using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication2.Pages.BusinessService;

namespace WebApplication2.Pages.Auth
{
    public class VerifyOTPModel : PageModel
    {
        private readonly IUserService _userService;
        private readonly ITokenService _tokenService;

        public VerifyOTPModel(IUserService userService, ITokenService tokenService)
        {
            _userService = userService;
            _tokenService = tokenService;
        }

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string OTPCode { get; set; } = string.Empty;

        [TempData]
        public string Message { get; set; } = string.Empty;

        public bool IsSuccess { get; set; } = false;

        public void OnGet(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                Message = "Email không hợp lệ.";
                return;
            }

            Email = email;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(OTPCode))
            {
                Message = "Vui lòng nhập mã OTP.";
                return Page();
            }

            if (OTPCode.Length != 6)
            {
                Message = "Mã OTP phải có đúng 6 chữ số.";
                return Page();
            }

            try
            {
                // Validate OTP code
                if (!await _tokenService.ValidateTokenAsync(OTPCode))
                {
                    Message = "Mã OTP không hợp lệ hoặc đã hết hạn. Vui lòng yêu cầu mã mới.";
                    return Page();
                }

                // Get email from token
                var emailFromToken = await _tokenService.GetEmailByTokenAsync(OTPCode);
                if (string.IsNullOrEmpty(emailFromToken) || emailFromToken != Email)
                {
                    Message = "Mã OTP không khớp với email. Vui lòng kiểm tra lại.";
                    return Page();
                }

                // OTP is valid, redirect to reset password page
                Message = "Xác thực thành công! Bạn có thể đặt lại mật khẩu.";
                IsSuccess = true;

                // Store email in session for the next step
                HttpContext.Session.SetString("ResetPasswordEmail", Email);
                
                // Redirect to reset password page after a short delay
                return RedirectToPage("/Auth/ResetPassword", new { email = Email });
            }
            catch (Exception ex)
            {
                Message = $"Có lỗi xảy ra khi xác thực: {ex.Message}";
            }

            return Page();
        }
    }
}
