using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;
 
namespace WebApplication2.Pages
{
    public class HomeModel : PageModel
    {
        [TempData]
        public string Message { get; set; }
        private readonly AppDbContext _context;
 
        // 1️⃣ Danh sách cây đánh giá cao (trừ cây top nhất)
        public List<Plant> HighRatingPlants { get; set; } = new();
 
        // 2️⃣ Danh sách cây có nhiều lượt đánh giá nhất
        public List<Plant> MostReviewedPlants { get; set; } = new();
 
        // 3️⃣ Danh sách người đánh giá nhiều nhất
        public List<UserReviewStats> TopReviewers { get; set; } = new();
 
        // 4️⃣ Cây nổi bật nhất (điểm trung bình cao nhất)
        public Plant? TopPlant { get; set; }
 
        public HomeModel(AppDbContext context)
        {
            _context = context;
        }
 
        public void OnGet()
        {
            // 1️⃣ Lấy danh sách cây có điểm trung bình cao nhất (Có đánh giá)
            var highRatedQuery = _context.Plants
                .Where(p => p.Ratingcount > 0)
                .OrderByDescending(p => p.Avgrating);
 
            // Lấy cây top nhất và các cây tiếp theo
            TopPlant = highRatedQuery.FirstOrDefault();
            HighRatingPlants = highRatedQuery.Take(4).ToList();
 
            // 2️⃣ Lấy danh sách cây có nhiều lượt đánh giá nhất
            MostReviewedPlants = _context.Plants
                .Where(p => p.Ratingcount > 0)
                .OrderByDescending(p => p.Ratingcount)
                .ThenByDescending(p => p.Avgrating)
                .Take(4)
                .ToList();
 
            // 3️⃣ Lấy danh sách người dùng nhiều review nhất (TopReviewers)
            TopReviewers = _context.Plantreviews
    .Where(r => r.Userid != null && r.User != null)
    .GroupBy(r => new { r.Userid, r.User.Username, r.User.Avatar, r.User.Fullname })
    .Select(g => new UserReviewStats
    {
        UserId = g.Key.Userid,
        Username = g.Key.Username,
        FullName = g.Key.Fullname,
 
        TotalReviews = g.Count(),
        Avatar = g.Key.Avatar,
        AvgRating = g.Average(r => r.Rating ?? 0)
    })
    .OrderByDescending(x => x.TotalReviews)
    .ThenByDescending(x => x.AvgRating)
    .Take(3)
    .AsEnumerable() // chuyển sang client
    .Select(x => new UserReviewStats
    {
        UserId = x.UserId,
        Username = x.Username,
        TotalReviews = x.TotalReviews,
        Avatar = x.Avatar,
        FullName = x.FullName,
 
        AvgRating = Math.Round(x.AvgRating, 1)
 
    })
    .ToList();
        }
    }
 
    // Class phụ cho thống kê người đánh giá
    public class UserReviewStats
    {
        public int? UserId { get; set; }
        public string Username { get; set; } = "";
        public int TotalReviews { get; set; }
        public double AvgRating { get; set; }
        public string? Avatar { get; set; }
 
        public string FullName { get; set; } = "";
 
 
 
    }
}