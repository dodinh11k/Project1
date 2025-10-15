using System.Globalization;
using WebApplication2.Pages.Repos;
using WebApplication2.Models;
 
namespace WebApplication2.Pages.BusinessService
{
    public class PlantService : IPlantService
    {
        private readonly IPlantRepository _plantRepository;
        public PlantService(IPlantRepository plantRepository)
        {
            _plantRepository = plantRepository;
        }
 
        public async Task<List<Plant>> SearchPlantsAsync(string keyword, string region, string category, string datePlanted)
        {
            int? regionId = null, categoryId = null;
            DateTime? plantedDate = null;
 
            if (int.TryParse(region, out int rId)) regionId = rId;
            if (int.TryParse(category, out int cId)) categoryId = cId;
            if (DateTime.TryParseExact(datePlanted, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime date))
                plantedDate = date;
 
            return await _plantRepository.GetPlantsAsync(keyword, regionId, categoryId, plantedDate);
        }
 
        public async Task<List<Plant>> GetPlantsAsync()
        {
            return await _plantRepository.GetPlantsAsync();
        }
 
        public async Task<Plant?> GetPlantByIdAsync(int id)
        {
            return await _plantRepository.GetPlantByIdAsync(id);
        }
 
        public Task<(List<Plant> Plants, int TotalCount)> SearchPlantsAsync(
            string? keyword, string? region, string? category, DateTime? datePlanted, int page, int pageSize)
        {
            return _plantRepository.SearchPlantsAsync(keyword, region, category, datePlanted, page, pageSize);
        }
        public Task<List<Region>> GetRegionsAsync()
        {
            return _plantRepository.GetRegionsAsync();
        }
 
        public Task<List<Plantcategory>> GetCategoriesAsync()
        {
            return _plantRepository.GetCategoriesAsync();
        }
 
 
        public async Task<string> AddPlantAsync(Plant plant)
        {
            if (string.IsNullOrWhiteSpace(plant.Name))
                return "Tên cây không được để trống!";
 
            var exists = await _plantRepository.GetPlantsAsync(plant.Name, null, null, null);
            if (exists.Any())
                return "Tên cây đã tồn tại!";
 
            plant.Createdat = DateTime.Now;
            await _plantRepository.AddPlantAsync(plant);
            return "Thêm cây thành công!";
        }
 
        public async Task<string> UpdatePlantAsync(Plant plant, Plantdetail plantDetail)
        {
            if (string.IsNullOrWhiteSpace(plant.Name))
                return "Tên cây không được để trống!";
            await _plantRepository.UpdatePlantAsync(plant, plantDetail);
            return "Cập nhật cây thành công!";
        }
 
        public async Task<string> DeletePlantAsync(int id)
        {
            await _plantRepository.DeletePlantAsync(id);
            return "Xóa cây thành công!";
        }
 
 
        public async Task<List<Plant>> SearchPlantsAsync(string query)
        {
            return await _plantRepository.SearchPlantsAsync(query);
        }
 
        public async Task<int> GetTotalPlantsAsync()
        {
            return await _plantRepository.GetTotalPlantsAsync();
        }
 
        public async Task<List<Plant>> GetRecentPlantsAsync(int count)
        {
            return await _plantRepository.GetRecentPlantsAsync(count);
        }
        public async Task<List<Plant>> GetPlantsSortedAsync(string sortColumn, string sortOrder)
        {
            return await _plantRepository.GetPlantsSortedAsync(sortColumn, sortOrder);
        }
 
        public async Task<string> AddPlantDetailAsync(Plantdetail detail)
        {
            var result = await _plantRepository.AddPlantDetailAsync(detail);
            return result.Detailid > 0 ? "Thêm chi tiết thành công!" : "Có lỗi khi thêm chi tiết!";
        }
       
        public Task<List<Plant>> FilterPlantsAsync(string? name, int? regionId, DateTime? fromDate, DateTime? toDate)
        {
            return _plantRepository.FilterPlantsAsync(name, regionId, fromDate, toDate);
        }
       
    }
}