using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;
using WebApplication2.Pages.BusinessService;
using WebApplication2.Pages.Repos;
 
 
using System.Globalization;
 
namespace WebApplication2.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IPlantService _plantService;
        public IndexModel(IPlantService plantService)
        {
            _plantService = plantService;
        }
 
        [BindProperty(SupportsGet = true)]
        public string? Keyword { get; set; }
 
        [BindProperty(SupportsGet = true)]
        public string? Region { get; set; }
 
        [BindProperty(SupportsGet = true)]
        public string? Category { get; set; }
 
        [BindProperty(SupportsGet = true)]
        public DateTime? DatePlanted { get; set; }
 
        [BindProperty(SupportsGet = true), FromQuery(Name = "Page")]
        public int PageIndex { get; set; } = 1;
 
        public List<Plant> Plants { get; set; } = new();
        public List<Region> Regions { get; set; } = new();
        public List<Plantcategory> Categories { get; set; } = new();
        public int TotalCount { get; set; }
        public int PageSize { get; set; } = 9;
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
 
     
 
        public async Task OnGetAsync()
        {
           
            Categories = await _plantService.GetCategoriesAsync();
            Regions = await _plantService.GetRegionsAsync();
 
            (Plants, TotalCount) = await _plantService.SearchPlantsAsync(
                Keyword, Region, Category, DatePlanted, PageIndex, PageSize);
        }
    }
}