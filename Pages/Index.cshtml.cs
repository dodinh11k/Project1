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
 
        // 3️⃣ Danh sách người dùng tích cực nhất (Tổng điểm)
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
 
            // 3️⃣ Người dùng tích cực nhất: Tổng điểm = 10*reviews + tổng like
            var reviewBase = _context.Plantreviews.Where(r => r.Userid != null && r.User != null);
            var likeBase = _context.Reviewlikes.AsQueryable();

            var reviewerQuery = reviewBase
                .GroupBy(r => new { r.Userid, r.User.Username, r.User.Avatar, r.User.Fullname })
                .Select(g => new
                {
                    g.Key.Userid,
                    g.Key.Username,
                    g.Key.Fullname,
                    g.Key.Avatar,
                    TotalReviews = g.Count(),
                    AvgRating = g.Average(r => r.Rating ?? 0)
                });

            // Tính tổng like theo User bằng cách join like -> review rồi group theo Userid
            var likeCountsByUser = (from l in likeBase
                                    join r in reviewBase on l.Reviewid equals r.Reviewid
                                    group l by r.Userid into g
                                    select new { UserId = g.Key, TotalLikes = g.Count() });

            var activeUsers = reviewerQuery
                .GroupJoin(likeCountsByUser,
                    u => u.Userid,
                    l => l.UserId,
                    (u, likes) => new { u, likes = likes.FirstOrDefault() })
                .Select(x => new UserReviewStats
                {
                    UserId = x.u.Userid,
                    Username = x.u.Username,
                    FullName = x.u.Fullname,
                    Avatar = x.u.Avatar,
                    TotalReviews = x.u.TotalReviews,
                    AvgRating = x.u.AvgRating,
                    TotalLikes = x.likes != null ? x.likes.TotalLikes : 0,
                    TotalPoints = (x.u.TotalReviews * 10) + (x.likes != null ? x.likes.TotalLikes : 0)
                })
                .OrderByDescending(x => x.TotalPoints)
                .ThenByDescending(x => x.TotalReviews)
                .Take(3)
                .AsEnumerable()
                .Select(x => { x.AvgRating = Math.Round(x.AvgRating, 1); return x; })
                .ToList();

            TopReviewers = activeUsers;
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

        public int TotalLikes { get; set; }
        public int TotalPoints { get; set; }
 
 
 
    }
}