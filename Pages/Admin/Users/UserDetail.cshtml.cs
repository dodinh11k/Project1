using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;
using WebApplication2.Pages.BusinessService; // Namespace chứa IUserService
 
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
 
 