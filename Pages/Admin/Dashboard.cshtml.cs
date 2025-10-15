using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication2.Models;
using WebApplication2.Pages.BusinessService;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using System.Text.Json;
 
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

        // Datasets for charts
        public List<string> PlantsByRegionLabels { get; set; } = new();
        public List<int> PlantsByRegionCounts { get; set; } = new();

        public List<string> PlantsByCategoryLabels { get; set; } = new();
        public List<int> PlantsByCategoryCounts { get; set; } = new();

        public List<string> TopRatedPlantLabels { get; set; } = new();
        public List<double> TopRatedPlantValues { get; set; } = new();

        public List<string> MostReviewedPlantLabels { get; set; } = new();
        public List<int> MostReviewedPlantValues { get; set; } = new();
 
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

            // Build datasets for charts
            var allPlants = await _plantService.GetPlantsAsync();

            // Plants by region
            PlantsByRegionLabels = allPlants
                .GroupBy(p => p.Region?.Regionname ?? "Không rõ")
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToList();
            PlantsByRegionCounts = allPlants
                .GroupBy(p => p.Region?.Regionname ?? "Không rõ")
                .OrderByDescending(g => g.Count())
                .Select(g => g.Count())
                .ToList();

            // Plants by category
            PlantsByCategoryLabels = allPlants
                .GroupBy(p => p.Category?.Categoryname ?? "Không rõ")
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .ToList();
            PlantsByCategoryCounts = allPlants
                .GroupBy(p => p.Category?.Categoryname ?? "Không rõ")
                .OrderByDescending(g => g.Count())
                .Select(g => g.Count())
                .ToList();

            // Top rated plants (by average rating)
            var topRated = allPlants
                .Where(p => (p.Avgrating ?? 0) > 0)
                .OrderByDescending(p => p.Avgrating ?? 0)
                .ThenByDescending(p => p.Ratingcount ?? 0)
                .Take(5)
                .ToList();
            TopRatedPlantLabels = topRated.Select(p => p.Name ?? $"Plant #{p.Plantid}").ToList();
            TopRatedPlantValues = topRated.Select(p => Math.Round(p.Avgrating ?? 0, 2)).Select(v => (double)v).ToList();

            // Most reviewed plants (by rating count)
            var mostReviewed = allPlants
                .Where(p => (p.Ratingcount ?? 0) > 0)
                .OrderByDescending(p => p.Ratingcount ?? 0)
                .ThenByDescending(p => p.Avgrating ?? 0)
                .Take(5)
                .ToList();
            MostReviewedPlantLabels = mostReviewed.Select(p => p.Name ?? $"Plant #{p.Plantid}").ToList();
            MostReviewedPlantValues = mostReviewed.Select(p => p.Ratingcount ?? 0).ToList();
        }
    }
}