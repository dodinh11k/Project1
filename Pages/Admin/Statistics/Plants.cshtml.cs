using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;
 
 
namespace WebApplication2.Pages.Admin.Statistics
{
     [Authorize(Roles = "Admin")]
    public class PlantsModel : PageModel
    {
        private readonly AppDbContext _context;
 
        public PlantsModel(AppDbContext context)
        {
            _context = context;
        }
 
        public int TotalPlants { get; set; }
 
        public List<RegionStat> PlantsByRegion { get; set; } = new();
        public List<Plant> TopRatedPlants { get; set; } = new();
 
        public async Task OnGetAsync()
        {
            // Tổng số cây trồng
            TotalPlants = await _context.Plants.CountAsync();
 
            // Thống kê số lượng cây theo vùng
            PlantsByRegion = await _context.Plants
                .Where(p => p.Region != null)
                .GroupBy(p => p.Region!.Regionname)
                .Select(g => new RegionStat
                {
                    RegionName = g.Key,
                    Count = g.Count()
                }).ToListAsync();
 
            // Top cây trồng có đánh giá cao nhất
            TopRatedPlants = await _context.Plants
                .Where(p => p.Avgrating != null)
                .OrderByDescending(p => p.Avgrating)
                .ThenByDescending(p => p.Ratingcount)
                .Take(5)
                .ToListAsync();
        }
 
        public class RegionStat
        {
            public string RegionName { get; set; } = "";
            public int Count { get; set; }
        }
    }
}