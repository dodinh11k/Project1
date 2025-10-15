using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication2.Models;
using WebApplication2.Data;
using WebApplication2.Pages.BusinessService;
 
 
 
namespace WebApplication2.Pages.Auth
{
   
    public class RegisterModel : PageModel
    {
        [TempData]
        public string Message { get; set; }
        private readonly IUserService _userService;
 
        public RegisterModel(IUserService userService)
        {
            _userService = userService;
        }
 
        [BindProperty]
        public User User { get; set; }
 
       
 
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Message = "Vui lòng điền đầy đủ thông tin.";
                return Page();
            }
            var result = await _userService.Register(User);
 
            Message = result.Message;
 
            if (!result.Success)
 
                return Page();
                Message = "Đăng ký thành công!";
 
            return RedirectToPage("/Auth/Login");
        }
 
 
    }
}
 