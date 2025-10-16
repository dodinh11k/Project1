using WebApplication2.Models;
using WebApplication2.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
 
namespace WebApplication2.Pages.Repos
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly AppDbContext _context;
 
        public ReviewRepository(AppDbContext context)
        {
            _context = context;
        }
 
        public async Task<List<Plantreview>> GetAllAsync()
        {
            return await _context.Plantreviews.ToListAsync();
        }
 
        public async Task<List<Plantreview>> GetRecentReviewsAsync(int count)
        {
            return await _context.Plantreviews
                .Include(r => r.User)      // Lấy cả thông tin User nếu cần
                .Include(r => r.Plant)     // Lấy cả thông tin Plant nếu cần
                .OrderByDescending(r => r.Createdat)
                .Take(count)
                .ToListAsync();
        }
        public async Task<List<Plantreview>> GetReviewsByUserIdAsync(int userId)
        {
            // Bao gồm Plant để hiển thị tên cây trong đánh giá
            return await _context.Plantreviews
                .Where(r => r.Userid == userId)
                .Include(r => r.Plant)
                .OrderByDescending(r => r.Createdat)
                .ToListAsync();
        }

        public async Task<Dictionary<int, int>> CountLikesByReviewIdsAsync(IEnumerable<int> reviewIds)
        {
            var set = reviewIds.ToHashSet();
            return await _context.Reviewlikes
                .Where(l => set.Contains(l.Reviewid))
                .GroupBy(l => l.Reviewid)
                .Select(g => new { ReviewId = g.Key, Cnt = g.Count() })
                .ToDictionaryAsync(x => x.ReviewId, x => x.Cnt);
        }

        public async Task<int> CountLikesAsync(int reviewId)
        {
            return await _context.Reviewlikes.CountAsync(l => l.Reviewid == reviewId);
        }

        public async Task<bool> HasLikedAsync(int reviewId, int userId)
        {
            return await _context.Reviewlikes.AnyAsync(l => l.Reviewid == reviewId && l.Userid == userId);
        }

        public async Task<bool> ToggleLikeAsync(int reviewId, int userId)
        {
            var existed = await _context.Reviewlikes.FirstOrDefaultAsync(l => l.Reviewid == reviewId && l.Userid == userId);
            if (existed != null)
            {
                _context.Reviewlikes.Remove(existed);
                await _context.SaveChangesAsync();
                return false; // unliked
            }
            _context.Reviewlikes.Add(new Reviewlike
            {
                Reviewid = reviewId,
                Userid = userId,
            });
            await _context.SaveChangesAsync();
            return true; // liked
        }
    }
}