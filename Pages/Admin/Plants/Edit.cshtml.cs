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
    public class PlantsEditModel : PageModel
    {
        private readonly IPlantService _plantService;
 
        public PlantsEditModel(IPlantService plantService)
        {
            _plantService = plantService;
        }
 
        [BindProperty]
        public Plant Plant { get; set; } = new Plant();
 
        [BindProperty]
        public Plantdetail Detail { get; set; } = new Plantdetail();
 
        public List<Region> Regions { get; set; } = new();
        public List<Plantcategory> Categories { get; set; } = new();
        public string Message { get; set; }
 
        // GET: Hiển thị form sửa
        public async Task<IActionResult> OnGetAsync(int id)
        {
            Categories = await _plantService.GetCategoriesAsync();
            Regions = await _plantService.GetRegionsAsync();
 
            var plant = await _plantService.GetPlantByIdAsync(id);
            if (plant == null)
            {
                Message = "Không tìm thấy cây trồng!";
                return RedirectToPage("/Admin/Plants/Plants");
            }
            Plant = plant;
 
            // Lấy chi tiết đầu tiên nếu có
            Detail = plant.Plantdetails != null && plant.Plantdetails.Count > 0
                ? plant.Plantdetails.First()
                : new Plantdetail { Plantid = plant.Plantid };
 
            return Page();
        }
 
        // POST: Xử lý lưu thay đổi
        public async Task<IActionResult> OnPostAsync(int id)
        {
            // Kiểm tra cây trồng có tồn tại không
            var plantExists = await _plantService.GetPlantByIdAsync(id);
            if (plantExists == null)
            {
                Message = "Không tìm thấy cây trồng!";
                return Page();
            }
 
            // Gửi object Plant (đã nhận dữ liệu mới từ form) cho service xử lý cập nhật
            await _plantService.UpdatePlantAsync(Plant, Detail);
 
            TempData["Message"] = "Đã lưu thay đổi!";
            return RedirectToPage("/Admin/Plants/Plants");
        }
    }
}