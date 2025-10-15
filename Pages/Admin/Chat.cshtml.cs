using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication2.Models;
using WebApplication2.Pages.BusinessService;
 
namespace WebApplication2.Pages.Admin
{
    [Authorize]
    public class ChatModel : PageModel
    {
 
        private readonly IChatService _chatService;
 
        public ChatModel(IChatService chatService)
        {
            _chatService = chatService;
        }
 
        public List<User> Users { get; set; } = new List<User>();
 
        [BindProperty]
        public int ReceiverId { get; set; }
 
        public List<Message> Messages { get; set; } = new List<Message>();
 
        public int CurrentUserId
        {
            get
            {
                var claim = User.FindFirst("UserId");
                if (claim != null && int.TryParse(claim.Value, out var id))
                    return id;
                return 1;
            }
        }
 
        public async Task OnGetAsync(int? receiverId)
        {
            Users = await _chatService.GetChatUsersAsync(CurrentUserId);
 
            if (receiverId != null)
            {
                ReceiverId = receiverId.Value;
                Messages = await _chatService.GetMessagesAsync(CurrentUserId, ReceiverId);
                await _chatService.MarkMessagesAsReadAsync(ReceiverId, CurrentUserId);
 
 
            }
            else
            {
                Messages = new List<Message>();
            }
        }
    }
}