using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using WebApplication2.Models;
using WebApplication2.Pages.BusinessService;
 
namespace WebApplication2.ViewComponents
{
    public class ChatUserViewComponent : ViewComponent
    {
        private readonly IChatService _chatService;
 
        public ChatUserViewComponent(IChatService chatService)
        {
            _chatService = chatService;
        }
 
        public async Task<IViewComponentResult> InvokeAsync()
        {
            // ✅ Lấy UserId từ claims thay vì cookie
            int? currentUserId = null;
            var userIdClaim = HttpContext.User.FindFirst("UserId")?.Value;
 
            if (int.TryParse(userIdClaim, out var id))
                currentUserId = id;
 
            if (currentUserId == null)
            {
                // Chưa login → không hiển thị chat
                return View("Default", new ChatUserViewModel());
            }
 
            var adminUser = await _chatService.GetAdminUserAsync();
            var messages = new List<Message>();
 
            if (adminUser != null)
            {
                messages = await _chatService.GetMessagesUserAsync(currentUserId.Value, adminUser.Userid);
            }
 
            var vm = new ChatUserViewModel
            {
                CurrentUserId = currentUserId.Value,
                ReceiverId = adminUser?.Userid ?? 0,
                AdminUser = adminUser,
                Messages = messages
            };
 
            return View("Default", vm);
        }
    }
 
    // ViewModel để truyền qua view
    public class ChatUserViewModel
    {
        public int ReceiverId { get; set; }
        public int CurrentUserId { get; set; }
        public User? AdminUser { get; set; }
        public List<Message> Messages { get; set; } = new();
    }
}