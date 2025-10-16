using WebApplication2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
 
namespace WebApplication2.Pages.Repos
{
    public interface IReviewRepository
    {
        Task<List<Plantreview>> GetRecentReviewsAsync(int count);
        Task<List<Plantreview>> GetAllAsync();
        Task<List<Plantreview>> GetReviewsByUserIdAsync(int userId);
        Task<Dictionary<int, int>> CountLikesByReviewIdsAsync(IEnumerable<int> reviewIds);
        Task<int> CountLikesAsync(int reviewId);
        Task<bool> HasLikedAsync(int reviewId, int userId);
        Task<bool> ToggleLikeAsync(int reviewId, int userId);
 
    }
}