using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;
 
namespace WebApplication2.Pages.BusinessService
{
    public interface IMessageService
    {
        Task<List<Message>> GetRecentMessagesAsync(int count);
    }
}