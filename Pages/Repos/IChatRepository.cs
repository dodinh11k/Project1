using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;
 
 
namespace WebApplication2.Pages.Repos
{
    public interface IChatRepository
    {
 
        //Admin
        Task<List<User>> GetChatUsersAsync(int currentUserId);
        Task<User?> GetAdminUserAsync();
        Task<List<Message>> GetMessagesAsync(int userId1, int userId2);
        Task SendMessageAsync(int senderId, int receiverId, string content);
 
 
        // User
        Task<List<User>> GetAllUsersExceptAsync(int userId);
        Task<List<Message>> GetMessagesBetweenUsersAsync(int userId1, int userId2);
 
        Task<User?> GetUserByRoleAsync(string role);
        Task<Message> AddMessageAsync(Message message);
 
        Task MarkMessagesAsReadAsync(int senderId, int receiverId);
        Task<int> GetUnreadCountAsync(int userId);
 
 
 
 
 
    }
 
}