using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;
 
namespace WebApplication2.Pages.Admin.Statistics
{
     [Authorize(Roles = "Admin")]
    public class CategoriesModel : PageModel
    {
        private readonly AppDbContext _context;
 
        public CategoriesModel(AppDbContext context)
        {
            _context = context;
        }
 
        public List<CategoryStat> CategoryStats { get; set; } = new();
 
        public async Task OnGetAsync()
        {
            CategoryStats = await _context.Plants
                .Where(p => p.Category != null)
                .GroupBy(p => p.Category!.Categoryname)
                .Select(g => new CategoryStat
                {
                    CategoryName = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(c => c.Count)
                .ToListAsync();
        }
 
        public class CategoryStat
        {
            public string CategoryName { get; set; } = "";
            public int Count { get; set; }
        }
    }
}