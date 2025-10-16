using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;
using WebApplication2.Pages.BusinessService; // Namespace chứa IUserService
using System.Linq;
using System.Security.Claims;
 
namespace WebApplication2.Pages.Admin.Users
{
    public class UserDetailModel : PageModel
    {
        private readonly IUserService _userService;
        private readonly IReviewService _reviewService; // Nếu bạn có service riêng cho review
 
        public UserDetailModel(IUserService userService, IReviewService reviewService)
        {
            _userService = userService;
            _reviewService = reviewService;
        }
 
        public User User { get; set; }
        public List<Plantreview> UserReviews { get; set; }
        public Dictionary<int, int> ReviewLikeCounts { get; set; } = new();
        public int TotalPoints { get; set; }
        public int? CurrentUserId { get; set; }
 
        public async Task<IActionResult> OnGetAsync(int id)
        {
            User = await _userService.GetUserByIdAsync(id);
            if (User == null)
            {
                // Có thể trả về trang danh sách hoặc hiển thị thông báo ngay trên trang
                return RedirectToPage("/Admin/Users/Index");
            }
            // Lấy các đánh giá của user này (thường là join Plantreview với Plant)
            UserReviews = await _reviewService.GetReviewsByUserIdAsync(id);

            // Like counts theo review
            var reviewIds = UserReviews.Select(r => r.Reviewid).ToList();
            ReviewLikeCounts = reviewIds.Count > 0
                ? await _reviewService.CountLikesByReviewIdsAsync(reviewIds)
                : new Dictionary<int, int>();

            // Tính Tổng điểm: mỗi review 10 điểm + tổng like (1 điểm mỗi like)
            var reviewPoints = (UserReviews?.Count ?? 0) * 10;
            var likePoints = ReviewLikeCounts.Values.Sum();
            TotalPoints = reviewPoints + likePoints;

            // Lấy user id hiện tại (để dùng cho UI like nếu cần)
            var claim = User?.Userid; // chi tiết trang là user được xem
            var currentUserIdClaim = HttpContext.User?.FindFirst("UserId")?.Value;
            if (int.TryParse(currentUserIdClaim, out var uid)) CurrentUserId = uid;
            return Page();
        }
        public class SafeUserProfileViewModel
        {
            public int UserId { get; set; }
            public string Fullname { get; set; }
            public string Username { get; set; }
            public string Avatar { get; set; }
            public string Role { get; set; }
            public int TotalReviews { get; set; }
            public double AvgRating { get; set; }
        }
    }
}
 
 