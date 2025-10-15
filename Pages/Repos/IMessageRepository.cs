using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;
 
namespace WebApplication2.Pages.Repos
{
    public interface IMessageRepository
    {
        Task<List<Message>> GetRecentMessagesAsync(int count);
 
        Task<List<Message>> GetAllAsync();
    }
}