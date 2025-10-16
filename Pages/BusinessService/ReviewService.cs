using WebApplication2.Models;
using WebApplication2.Pages.Repos;
using System.Collections.Generic;
using System.Threading.Tasks;
 
namespace WebApplication2.Pages.BusinessService
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;
 
        public ReviewService(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }
 
        public async Task<List<Plantreview>> GetRecentReviewsAsync(int count)
        {
            return await _reviewRepository.GetRecentReviewsAsync(count);
        }
        public async Task<List<Plantreview>> GetReviewsByUserIdAsync(int userId)
        {
            return await _reviewRepository.GetReviewsByUserIdAsync(userId);
        }
 
        public async Task<Dictionary<int, int>> CountLikesByReviewIdsAsync(IEnumerable<int> reviewIds)
        {
            return await _reviewRepository.CountLikesByReviewIdsAsync(reviewIds);
        }

        public async Task<int> CountLikesAsync(int reviewId)
        {
            return await _reviewRepository.CountLikesAsync(reviewId);
        }

        public async Task<bool> HasLikedAsync(int reviewId, int userId)
        {
            return await _reviewRepository.HasLikedAsync(reviewId, userId);
        }

        public async Task<bool> ToggleLikeAsync(int reviewId, int userId)
        {
            return await _reviewRepository.ToggleLikeAsync(reviewId, userId);
        }
    }
}