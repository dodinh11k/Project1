using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;
using WebApplication2.Data;
 
 
 
 
namespace WebApplication2.Pages.Repos
{
    public class ChatRepository : IChatRepository
    {
        private readonly AppDbContext _context;
        public ChatRepository(AppDbContext context)
        {
            _context = context;
        }
 
        public async Task<List<Message>> GetMessagesAsync(int userId1, int userId2)
        {
            return await _context.Messages
                .Where(m => (m.Senderid == userId1 && m.Receiverid == userId2)
                         || (m.Senderid == userId2 && m.Receiverid == userId1))
                .OrderBy(m => m.Createdat)
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
               
 
                .ToListAsync();
        }
 
 
 
        public async Task SendMessageAsync(int senderId, int receiverId, string content)
        {
            var message = new Message
            {
                Senderid = senderId,
                Receiverid = receiverId,
                Content = content,
                Isread = false,
                Createdat = DateTime.Now
            };
            _context.Messages.Add(message);
            await _context.SaveChangesAsync();
        }
 
        public async Task<List<User>> GetChatUsersAsync(int currentUserId)
        {
            return await _context.Users
                .Where(u => u.Role == "User" && u.Userid != currentUserId)
                .ToListAsync();
        }
 
 
        //User
 
        public async Task<List<User>> GetAllUsersExceptAsync(int userId)
        {
            return await _context.Users
                .Where(u => u.Userid != userId)
                .ToListAsync();
        }
 
        public async Task<List<Message>> GetMessagesBetweenUsersAsync(int userId1, int userId2)
        {
            return await _context.Messages
                .Where(m =>
                    (m.Senderid == userId1 && m.Receiverid == userId2) ||
                    (m.Senderid == userId2 && m.Receiverid == userId1))
                .OrderBy(m => m.Createdat)
                .ToListAsync();
        }
 
        public async Task<User?> GetUserByRoleAsync(string role)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Role != null && u.Role.ToLower() == role.ToLower());
        }
        public async Task<Message> AddMessageAsync(Message message)
        {
            if (message.Isread == null) message.Isread = false;
            _context.Messages.Add(message);
            await _context.SaveChangesAsync();
            return message;
        }
 
        public async Task<User?> GetAdminUserAsync()
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Role == "Admin");
        }
        public async Task MarkMessagesAsReadAsync(int senderId, int receiverId)
        {
            var unread = await _context.Messages
                .Where(m => m.Senderid == senderId
         && m.Receiverid == receiverId
         && (m.Isread == false || m.Isread == null))
                .ToListAsync();
 
            foreach (var msg in unread)
            {
                msg.Isread = true;
            }
 
            await _context.SaveChangesAsync();
        }
 
        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await _context.Messages
                .CountAsync(m => m.Receiverid == userId && (m.Isread == false || m.Isread == null)
 );
        }
 
 
 
 
 
 
    }
}
 