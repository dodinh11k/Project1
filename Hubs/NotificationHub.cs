using Microsoft.AspNetCore.SignalR;

namespace WebApplication2.Hubs
{
    public class NotificationHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            var http = Context.GetHttpContext();
            var userIdStr = http?.Request.Query["userId"].ToString();
            if (int.TryParse(userIdStr, out var uid))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"user:{uid}");
            }
            await base.OnConnectedAsync();
        }
    }
}


