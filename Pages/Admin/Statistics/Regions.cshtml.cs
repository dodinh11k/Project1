using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;
 
namespace WebApplication2.Pages.Admin.Statistics
{
     [Authorize(Roles = "Admin")]
    public class RegionsModel : PageModel
    {
        private readonly AppDbContext _context;
 
        public RegionsModel(AppDbContext context)
        {
            _context = context;
        }
 
        public List<RegionStat> RegionStats { get; set; } = new();
 
        public async Task OnGetAsync()
        {
            RegionStats = await _context.Plants
                .Where(p => p.Region != null)
                .GroupBy(p => p.Region!.Regionname)
                .Select(g => new RegionStat
                {
                    RegionName = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(r => r.Count)
                .ToListAsync();
        }
 
        public class RegionStat
        {
            public string RegionName { get; set; } = "";
            public int Count { get; set; }
        }
    }
}