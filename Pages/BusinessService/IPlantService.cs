using WebApplication2.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
 
namespace WebApplication2.Pages.BusinessService
{
    public interface IPlantService
    {
 
        // public interface IPlantService
        // {
        //     Task<(List<Plant> Plants, int TotalCount)> SearchPlantsAsync(
        //         string? keyword, string? region, string? category, DateTime? datePlanted, int page, int pageSize);
 
        //     Task<List<Region>> GetRegionsAsync();
        //     Task<List<Plantcategory>> GetCategoriesAsync();
        // }
        Task<(List<Plant> Plants, int TotalCount)> SearchPlantsAsync(
        string keyword, string region, string category, DateTime? datePlanted,
        int pageIndex, int pageSize);
        // Tìm kiếm cây theo nhiều tham số
        Task<List<Plant>> SearchPlantsAsync(string keyword, string region, string category, string datePlanted);
 
        // Tìm kiếm cây đơn giản qua chuỗi query
        Task<List<Plant>> SearchPlantsAsync(string query);
 
        // Lấy tất cả cây
        Task<List<Plant>> GetPlantsAsync();
 
        // Lấy cây theo Id
        Task<Plant?> GetPlantByIdAsync(int id);
 
        // CRUD
        Task<string> AddPlantAsync(Plant plant);
        Task<string> UpdatePlantAsync(Plant plant, Plantdetail plantDetail);
        Task<string> DeletePlantAsync(int id);
 
        // Lấy danh sách loại cây
        Task<List<Plantcategory>> GetCategoriesAsync();
 
        // Lấy danh sách vùng miền
        Task<List<Region>> GetRegionsAsync();
 
 
 
        // Dashboard: Tổng số cây
        Task<int> GetTotalPlantsAsync();
        Task<List<Plant>> GetRecentPlantsAsync(int count);
        Task<List<Plant>> GetPlantsSortedAsync(string sortColumn, string sortOrder);
 
        Task<string> AddPlantDetailAsync(Plantdetail detail);
       
 
 
 
        Task<List<Plant>> FilterPlantsAsync(string? name, int? regionId, DateTime? fromDate, DateTime? toDate);
   
    }
}