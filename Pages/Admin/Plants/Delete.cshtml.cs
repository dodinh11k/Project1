using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication2.Models;
using WebApplication2.Pages.BusinessService;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
 
namespace WebApplication2.Pages.Admin.Plants
{
   
    [Authorize(Roles = "Admin")]
    public class PlantsDeleteModel : PageModel
    {
        private readonly IPlantService _plantService;
 
        public PlantsDeleteModel(IPlantService plantService)
        {
            _plantService = plantService;
        }
 
        [BindProperty]
        public Plant? Plant { get; set; }
        public string Message { get; set; }
 
        public async Task<IActionResult> OnGetAsync(int id)
        {
            var Plant = await _plantService.GetPlantByIdAsync(id);
 
            if (Plant == null)
            {
                TempData["Message"] = "Không tìm thấy tài khoản!";
                return RedirectToPage("/Admin/Plants/Plants");
            }
            await _plantService.DeletePlantAsync(id);
            TempData["Message"] = $"Đã xóa cây trồng '{Plant.Name}' thành công!";
            return RedirectToPage("/Admin/Plants/Plants");
        }
 
        public async Task<IActionResult> OnPostAsync(int id)
        {
            Plant = await _plantService.GetPlantByIdAsync(id);
            if (Plant == null)
            {
                TempData["Message"] = "Không tìm thấy cây trồng!";
                return RedirectToPage("/Admin/Plants/Plants");
            }
            await _plantService.DeletePlantAsync(id);
            TempData["Message"] = $"Đã xóa cây trồng '{Plant.Name}' thành công!";
            return RedirectToPage("/Admin/Plants/Plants");
        }
    }
}