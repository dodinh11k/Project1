using WebApplication2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
 
namespace WebApplication2.Pages.BusinessService
{
    public interface IReviewService
    {
        Task<List<Plantreview>> GetRecentReviewsAsync(int count);
        Task<List<Plantreview>> GetReviewsByUserIdAsync(int userId);
    }
}