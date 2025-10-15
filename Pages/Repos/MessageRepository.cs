using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;
using WebApplication2.Data;
using System.Linq;
 
namespace WebApplication2.Pages.Repos
{
    public class MessageRepository : IMessageRepository
    {
        private readonly AppDbContext _context;
 
        public MessageRepository(AppDbContext context)
        {
            _context = context;
        }
 
        public async Task<List<Message>> GetAllAsync()
        {
            return await _context.Messages.ToListAsync();
        }
 
        public async Task<List<Message>> GetRecentMessagesAsync(int count)
        {
            return await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .OrderByDescending(m => m.Createdat)
                .Take(count)
                .ToListAsync();
        }
    }
}