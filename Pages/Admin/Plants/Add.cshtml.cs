using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;
using WebApplication2.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Pages.BusinessService;
using Microsoft.AspNetCore.Authorization;
 
 
namespace WebApplication2.Pages.Admin.Plants
{
    // [Authorize(Roles = "Admin")]
    public class PlantsAddModel : PageModel
    {
        private readonly IPlantService _plantService;
 
        public PlantsAddModel(IPlantService context)
        {
            _plantService = context;
        }
 
        [BindProperty]
        public Plant Plant { get; set; } = new Plant();
 
        // THÊM HAI PROPERTY DƯỚI ĐÂY:
        public List<Plantcategory> Categories { get; set; } = new();
        public List<Region> Regions { get; set; } = new();
        [BindProperty]
        public Plantdetail PlantDetail { get; set; } = new Plantdetail();
 
        public string? Message { get; set; }
 
        // Khi hiển thị form lần đầu
        public async Task OnGetAsync()
        {
            Categories = await _plantService.GetCategoriesAsync();
            Regions = await _plantService.GetRegionsAsync();
        }
 
        // Xử lý submit
        public async Task<IActionResult> OnPostAsync()
        {
            // Nạp lại dữ liệu dropdown nếu có lỗi
            Categories = await _plantService.GetCategoriesAsync();
            Regions = await _plantService.GetRegionsAsync();
 
            // Thêm cây trồng
            var message = await _plantService.AddPlantAsync(Plant);
 
            if (message == "Thêm cây thành công!")
            {
                // Gán PlantId cho PlantDetail
                PlantDetail.Plantid = Plant.Plantid;
 
                // Thêm chi tiết cây trồng
                var detailMessage = await _plantService.AddPlantDetailAsync(PlantDetail);
 
                // Có thể kiểm tra detailMessage nếu muốn xử lý lỗi chi tiết
                TempData["Message"] = message; // Thông báo thành công
                return RedirectToPage("/Admin/Plants/Plants");
            }
 
            // Trường hợp lỗi, giữ lại trang để hiển thị thông báo lỗi
            Message = message; // Gán thông báo lỗi cho Model để hiển thị trên Razor
            return Page();
        }
    }
}