using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;
using WebApplication2.Pages.BusinessService;
 
namespace WebApplication2.Pages.Admin.Plants
{
     [Authorize(Roles = "Admin")]
    public class PlantsModel : PageModel
    {
        private readonly IPlantService _plantService;
 
 
        public List<Plant> Plants { get; set; } = new();
        public List<Region> Regions { get; set; } = new();
 
        public string SortColumn { get; set; }
        public string SortOrder { get; set; }
 
        public PlantsModel(IPlantService plantService)
        {
            _plantService = plantService;
 
        }
 
        // Load dữ liệu ban đầu
        public async Task OnGetAsync(string sortColumn, string sortOrder)
        {
            SortColumn = string.IsNullOrEmpty(sortColumn) ? "Plantid" : sortColumn;
            SortOrder = string.IsNullOrEmpty(sortOrder) ? "asc" : sortOrder;
 
            Plants = await _plantService.GetPlantsSortedAsync(SortColumn, SortOrder);
            Regions = await _plantService.GetRegionsAsync();
        }
 
        // AJAX filter
        public async Task<PartialViewResult> OnGetFilterAsync(string? Name, int? RegionId, DateTime? FromDate, DateTime? ToDate)
        {
            Console.WriteLine("=== [OnGetFilter] Method Invoked ===");
            Console.WriteLine($"[Filter] Name={Name}, RegionId={RegionId}, FromDate={FromDate}, ToDate={ToDate}");
 
            var filteredPlants = await _plantService.FilterPlantsAsync(Name, RegionId, FromDate, ToDate);
 
            return Partial("_PlantsTable", filteredPlants);
        }
 
 
    }
}