using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;
using WebApplication2.Pages.BusinessService;
 
namespace WebApplication2.Pages.Auth
{
    [Authorize]
    public class SearchModel : PageModel
    {
        private readonly IPlantService _plantService;
 
        public SearchModel(IPlantService plantService)
        {
            _plantService = plantService;
        }
 
        // Thuộc tính để bind từ form tìm kiếm
        [BindProperty(SupportsGet = true)]
        public string Query { get; set; } = "";
 
        // Danh sách kết quả
        public List<Plant> Plants { get; set; } = new List<Plant>();
 
       
        public async Task OnGetAsync()
        {
            if (!string.IsNullOrWhiteSpace(Query))
            {
                Plants = await _plantService.SearchPlantsAsync(Query);
            }
            else
            {
                Plants = new List<Plant>();
            }
        }
 
       
        public async Task<IActionResult> OnPostAsync()
        {
            if (!string.IsNullOrWhiteSpace(Query))
            {
                Plants = await _plantService.SearchPlantsAsync(Query);
            }
            else
            {
                Plants = new List<Plant>();
            }
            return Page();
        }
    }
}