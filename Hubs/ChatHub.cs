using Microsoft.AspNetCore.SignalR;
using WebApplication2.Pages.BusinessService;
using WebApplication2.Models;
 
namespace WebApplication2.Hubs
{
    public class ChatHub : Hub
    {
        private readonly IChatService _chatService;
        private readonly IUserService _userService;
 
        public ChatHub(IChatService chatService, IUserService userService)
        {
            _chatService = chatService;
            _userService = userService;
        }
 
        public override async Task OnConnectedAsync()
        {
            var http = Context.GetHttpContext();
            var qsUserId = http?.Request.Query["userId"].ToString();
            var cookieUserId = http?.Request.Cookies["UserId"];
 
            var userIdStr = string.IsNullOrWhiteSpace(qsUserId)
                ? cookieUserId
                : qsUserId;
 
            if (int.TryParse(userIdStr, out var uid))
            {
                // Add mỗi connection vào group theo userId
                await Groups.AddToGroupAsync(Context.ConnectionId, $"user:{uid}");
                Console.WriteLine($"✅ Connected user:{uid} - {Context.ConnectionId}");
            }
 
            await base.OnConnectedAsync();
        }
 
        // ✅ Gửi tin nhắn giữa user ↔ admin
        public async Task SendMessage(int senderId, int receiverId, string content)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(content)) return;
 
                var msg = await _chatService.SaveMessageAsync(senderId, receiverId, content);
                var sender = await _userService.GetUserByIdAsync(senderId);
 
                var response = new
                {
                    senderId = msg.Senderid,
                    receiverId = msg.Receiverid,
                    content = msg.Content,
                    createdAt = msg.Createdat,
                    senderName = sender?.Username ?? $"User {senderId}"
                };
 
                // Gửi cho người nhận
                await Clients.Group($"user:{receiverId}").SendAsync("ReceiveMessage", response);
 
                // Gửi lại cho chính người gửi (hiển thị tức thì)
                await Clients.Group($"user:{senderId}").SendAsync("ReceiveMessage", response);
 
                Console.WriteLine($"📩 Message from {senderId} to {receiverId}: {content}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ SendMessage error: {ex}");
                throw;
            }
        }
 
        // ✅ Đánh dấu tin nhắn đã đọc
        public async Task MarkAsRead(int senderId, int receiverId)
        {
            await _chatService.MarkMessagesAsReadAsync(senderId, receiverId);
 
            // Gửi thông báo lại cho cả hai phía
            await Clients.Group($"user:{senderId}").SendAsync("MessagesMarkedAsRead", new
            {
                senderId,
                receiverId
            });
 
            await Clients.Group($"user:{receiverId}").SendAsync("MessagesMarkedAsRead", new
            {
                senderId,
                receiverId
            });
        }
    }
}
 