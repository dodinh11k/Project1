using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;
using WebApplication2.Pages.Repos;
 
 
 
using System;
namespace WebApplication2.Pages.BusinessService
{
 
    public class ChatService : IChatService
    {
        private readonly IChatRepository _repo;
        public ChatService(IChatRepository repo)
        {
            _repo = repo;
        }
        //Admin
        public async Task<List<Message>> GetMessagesAsync(int userId1, int userId2)
        {
            return await _repo.GetMessagesAsync(userId1, userId2);
        }
        public async Task SendMessageAsync(int senderId, int receiverId, string content)
        {
            await _repo.SendMessageAsync(senderId, receiverId, content);
        }
        public async Task<List<User>> GetChatUsersAsync(int currentUserId)
        {
            return await _repo.GetChatUsersAsync(currentUserId);
        }
        // End
 
 
 
 
        // User
        public async Task<List<Message>> GetMessagesUserAsync(int senderId, int receiverId)
        {
            return await _repo.GetMessagesBetweenUsersAsync(senderId, receiverId);
        }
 
        public async Task SendMessageUserAsync(int senderId, int receiverId, string content)
        {
            await _repo.SendMessageAsync(senderId, receiverId, content);
        }
 
        public async Task<User?> GetAdminUserAsync()
        {
            return await _repo.GetUserByRoleAsync("Admin");
        }
 
        // End
 
        public async Task<Message> SaveMessageAsync(int senderId, int receiverId, string content)
        {
            var msg = new Message
            {
                Senderid = senderId,
                Receiverid = receiverId,
                Content = content,
                Createdat = DateTime.Now,
                Isread=false
 
                // ... các trường khác
            };
 
            return await _repo.AddMessageAsync(msg);
        }
        public async Task MarkMessagesAsReadAsync(int senderId, int receiverId)
        {
            await _repo.MarkMessagesAsReadAsync(senderId, receiverId);
        }
    }
}