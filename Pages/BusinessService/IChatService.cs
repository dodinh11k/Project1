using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;
namespace WebApplication2.Pages.BusinessService
{
    public interface IChatService
    {
 
        // Admin
        Task<List<User>> GetChatUsersAsync(int currentUserId);
        Task<List<Message>> GetMessagesAsync(int userId1, int userId2);
        Task SendMessageAsync(int senderId, int receiverId, string content);
 
 
 
        // User
        Task<List<Message>> GetMessagesUserAsync(int senderId, int receiverId);
        Task SendMessageUserAsync(int senderId, int receiverId, string content);
 
 
        Task<User?> GetAdminUserAsync();
 
 
        Task<Message> SaveMessageAsync(int senderId, int receiverId, string content);
 
        Task MarkMessagesAsReadAsync(int senderId, int receiverId);
       
 
 
 
 
 
 
 
 
    }
}