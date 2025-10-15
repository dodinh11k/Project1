using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication2.Models;
using WebApplication2.Pages.BusinessService;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
 
namespace WebApplication2.Pages.Admin
{
    [Authorize(Roles = "Admin")]
    public class DashboardModel : PageModel
    {
        private readonly IUserService _userService;
        private readonly IPlantService _plantService;
        private readonly IReviewService _reviewService;
        private readonly IMessageService _messageService;
 
 
        public DashboardModel(IUserService userService, IPlantService plantService, IReviewService reviewService, IMessageService messageService)
        {
            _userService = userService;
            _plantService = plantService;
            _reviewService = reviewService;
            _messageService = messageService;
        }
        public int TotalUsers { get; set; }
        public int TotalPlants { get; set; }
        public int TotalViews { get; set; }
       
 
        public List<User> RecentUsers { get; set; }
        public List<Plant> RecentPlants { get; set; }
        // Nếu chưa có các service cho Review, Message, có thể bỏ qua tạm thời
        public List<Plantreview> RecentReviews { get; set; }
        public List<Message> RecentMessages { get; set; }
 
        public async Task OnGetAsync()
        {
            // Tổng số lượng
            TotalUsers = await _userService.GetTotalUsersAsync();
            TotalPlants = await _plantService.GetTotalPlantsAsync();
            // TotalViews = await _guideService.GetTotalViewsAsync();
 
            // Người dùng mới
            RecentUsers = await _userService.GetRecentUsersAsync(5);
 
            // Cây mới
            RecentPlants = await _plantService.GetRecentPlantsAsync(5);
 
            RecentReviews = await _reviewService.GetRecentReviewsAsync(5);
           
            RecentMessages = await _messageService.GetRecentMessagesAsync(5);
        }
    }
}