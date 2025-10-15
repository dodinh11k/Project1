using WebApplication2.Models;
 
 
 
namespace WebApplication2.Pages.Repos
{
    public interface IPlantRepository
    {
 
 
        Task<(List<Plant> Plants, int TotalCount)> SearchPlantsAsync(
            string? keyword, string? region, string? category, DateTime? datePlanted, int page, int pageSize);
 
        Task<List<Region>> GetRegionsAsync();
        Task<List<Plantcategory>> GetCategoriesAsync();
        Task<(List<Plant> Plants, int TotalCount)> GetPlantsPagedAsync(
        string keyword, string region, string category, DateTime? datePlanted,
        int pageIndex, int pageSize);
 
        List<Plant> GetRecentPlants(int count);
        Task<List<Plant>> GetPlantsAsync(); // Lấy tất cả
        Task<List<Plant>> GetPlantsAsync(string keyword, int? regionId, int? categoryId, DateTime? datePlanted);
 
        Task<Plant?> GetPlantByIdAsync(int id); // Lấy theo id
        Task AddPlantAsync(Plant plant); // Thêm
        Task UpdatePlantAsync(Plant plant, Plantdetail plantDetail);
        Task DeletePlantAsync(int id); // Xóa
        Task<List<Plant>> SearchPlantsAsync(string query);
        Task<int> GetTotalPlantsAsync();
        Task<List<Plant>> GetRecentPlantsAsync(int count);
        Task<List<Plant>> GetPlantsSortedAsync(string sortColumn, string sortOrder);
        Task<Plantdetail> AddPlantDetailAsync(Plantdetail detail);
        Task<List<Plant>> GetAllAsync();
 
        Task<List<Plant>> FilterPlantsAsync(string? name, int? regionId, DateTime? fromDate, DateTime? toDate);
 
    }
}