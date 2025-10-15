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
    }
}