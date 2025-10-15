using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication2.Models;
using WebApplication2.Pages.BusinessService;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
 
namespace WebApplication2.Pages.Admin.Plants
{
     [Authorize(Roles = "Admin")]
    public class SearchAdminModel : PageModel
    {
        private readonly IPlantService _plantService;
 
        public SearchAdminModel(IPlantService plantService)
        {
            _plantService = plantService;
        }
 
        [BindProperty(SupportsGet = true)]
        public string Query { get; set; }
 
        public List<Plant> SearchResults { get; set; } = new();
 
        public async Task OnGetAsync()
        {
            SearchResults = await _plantService.SearchPlantsAsync(Query);
        }
    }
}