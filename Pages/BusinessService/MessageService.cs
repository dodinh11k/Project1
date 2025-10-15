using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;
using WebApplication2.Pages.Repos;
 
namespace WebApplication2.Pages.BusinessService
{
    public class MessageService : IMessageService
    {
        private readonly IMessageRepository _messageRepository;
 
        public MessageService(IMessageRepository messageRepository)
        {
            _messageRepository = messageRepository;
        }
 
        public async Task<List<Message>> GetRecentMessagesAsync(int count)
        {
            return await _messageRepository.GetRecentMessagesAsync(count);
        }
    }
}