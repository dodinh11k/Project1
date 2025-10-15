using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication2.Models;
using WebApplication2.Pages.BusinessService;
 
namespace WebApplication2.Pages.Auth
{
    [Authorize]
    public class ChatUserModel : PageModel
    {
        private readonly IChatService _chatService;
 
        public ChatUserModel(IChatService chatService)
        {
            _chatService = chatService;
        }
 
        [BindProperty]
        public int ReceiverId { get; set; }
 
        [BindProperty]
        public string MessageContent { get; set; } = string.Empty;
 
        // ✅ Lấy UserId từ cookie
        public int? CurrentUserId
        {
            get
            {
                var userIdCookie = Request.Cookies["UserId"];
                if (int.TryParse(userIdCookie, out var id))
                    return id;
                return null;
            }
        }
 
        public IActionResult OnGet()
        {
            if (CurrentUserId == null)
                return RedirectToPage("/Auth/Login");
 
            // load view component
            return Page();
        }
 
       
    }
   
}