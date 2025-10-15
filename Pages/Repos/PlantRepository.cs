using WebApplication2.Data;
using WebApplication2.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Pages.BusinessService;
 
 
namespace WebApplication2.Pages.Repos
{
    public class PlantRepository : IPlantRepository
    {
        private readonly AppDbContext _context;
        public PlantRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Plantcategory>> GetCategoriesAsync()
        {
            return await _context.Plantcategories.ToListAsync();
        }
 
        public async Task<List<Region>> GetRegionsAsync()
        {
            return await _context.Regions.ToListAsync();
        }
 
        public async Task<List<Plant>> GetPlantsAsync()
        {
            return await _context.Plants
            .Include(p => p.Region)
            .Include(p => p.Category)
            .ToListAsync();
        }
 
        public async Task<Plant?> GetPlantByIdAsync(int id)
        {
            return await _context.Plants
            .Include(p => p.Region)
            .Include(p => p.Plantdetails)
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Plantid == id);
        }
 
        public async Task AddPlantAsync(Plant plant)
        {
            await _context.Plants.AddAsync(plant);
            await _context.SaveChangesAsync();
        }
 
        public async Task UpdatePlantAsync(Plant plant, Plantdetail plantDetail)
        {
            var plantInDb = await _context.Plants.FindAsync(plant.Plantid);
            var plantDetailInDb = await _context.Plantdetails
                .FirstOrDefaultAsync(pd => pd.Plantid == plant.Plantid);
 
            if (plantInDb != null)
            {
                // Update Plant table
                plantInDb.Name = plant.Name;
                plantInDb.Scientificname = plant.Scientificname;
                plantInDb.Origin = plant.Origin;
                plantInDb.Status = plant.Status;
                plantInDb.Imageurl = plant.Imageurl;
                plantInDb.Categoryid = plant.Categoryid;
                plantInDb.Regionid = plant.Regionid;
                plantInDb.Avgrating = plant.Avgrating;
                plantInDb.Ratingcount = plant.Ratingcount;
            }
 
            if (plantDetailInDb != null && plantDetail != null)
            {
                // Update PlantDetail table
                plantDetailInDb.Title = plantDetail.Title;
                plantDetailInDb.Detailtext = plantDetail.Detailtext;
                plantDetailInDb.Imageurl = plantDetail.Imageurl;
                plantDetailInDb.Growthduration = plantDetail.Growthduration;
                plantDetailInDb.Harvestseason = plantDetail.Harvestseason;
                plantDetailInDb.Soilrequirements = plantDetail.Soilrequirements;
                plantDetailInDb.Climaterequirements = plantDetail.Climaterequirements;
                plantDetailInDb.Identificationsigns = plantDetail.Identificationsigns;
                plantDetailInDb.Commondiseases = plantDetail.Commondiseases;
                plantDetailInDb.Suitableclimate = plantDetail.Suitableclimate;
                plantDetailInDb.Wateringneeds = plantDetail.Wateringneeds;
                plantDetailInDb.Fertilizationguidelines = plantDetail.Fertilizationguidelines;
                plantDetailInDb.Usage = plantDetail.Usage;
                plantDetailInDb.Caretips = plantDetail.Caretips;
            }
 
            await _context.SaveChangesAsync();
 
 
        }
        public async Task DeletePlantAsync(int id)
        {
            var plant = await _context.Plants.FindAsync(id);
            if (plant != null)
            {
                _context.Plants.Remove(plant);
                await _context.SaveChangesAsync();
            }
        }
 
        public async Task<List<Plant>> GetPlantsAsync(string keyword, int? regionId, int? categoryId, DateTime? datePlanted)
        {
            var query = _context.Plants
                .Include(p => p.Region)
                .Include(p => p.Category)
                .AsQueryable();
 
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string lowerKeyword = keyword.Trim().ToLower();
 
                query = query.Where(p =>
                    !string.IsNullOrEmpty(p.Name) &&
                    (EF.Functions.ILike(p.Name, $"{lowerKeyword}%") ||     // bắt đầu bằng từ khóa
                     EF.Functions.ILike(p.Name, $"% {lowerKeyword}%"))     // từ khóa nằm giữa hoặc cuối
                );
            }
 
            if (regionId.HasValue)
                query = query.Where(p => p.Regionid == regionId.Value);
 
            if (categoryId.HasValue)
                query = query.Where(p => p.Categoryid == categoryId.Value);
 
            if (datePlanted.HasValue)
                query = query.Where(p => p.Createdat.HasValue &&
                                         p.Createdat.Value.Date == datePlanted.Value.Date);
 
            return await query
                .OrderByDescending(p => p.Createdat)
                .Take(50)
                .ToListAsync();
        }
        public async Task<(List<Plant> Plants, int TotalCount)> SearchPlantsAsync(
            string? keyword, string? region, string? category, DateTime? datePlanted, int page, int pageSize)
        {
            var query = _context.Plants
 
                .Include(p => p.Region)
                .Include(p => p.Category)
                .Include(p => p.Plantdetails)
                .AsQueryable();
 
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(p => p.Name.Contains(keyword));
            }
 
            if (!string.IsNullOrEmpty(region) && int.TryParse(region, out int regionId))
            {
                query = query.Where(p => p.Regionid == regionId);
            }
 
            if (!string.IsNullOrEmpty(category) && int.TryParse(category, out int categoryId))
            {
                query = query.Where(p => p.Categoryid == categoryId);
            }
 
            if (datePlanted.HasValue)
            {
                query = query.Where(p => p.Createdat.HasValue && p.Createdat.Value.Date == datePlanted.Value.Date);
            }
 
            var totalCount = await query.CountAsync();
 
            var plants = await query
                .OrderByDescending(p => p.Createdat)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
 
            return (plants, totalCount);
        }
        public async Task<List<Plant>> SearchPlantsAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return await _context.Plants
                    .OrderByDescending(p => p.Createdat)
                    .Take(30)
                    .ToListAsync();
            }
 
            string keyword = query.Trim().ToLower();
 
            return await _context.Plants
                .Where(p => !string.IsNullOrEmpty(p.Name) &&
                            EF.Functions.ILike(p.Name, $"{keyword}%") || // bắt đầu bằng từ khóa
                            EF.Functions.ILike(p.Name, $"% {keyword}%")   // từ khóa nằm giữa hoặc cuối
                )
                .OrderByDescending(p => p.Createdat)
                .Take(30)
                .ToListAsync();
        }
 
 
        public async Task<List<Plant>> GetRecentPlantsAsync(int count)
        {
            return await _context.Plants
                .Include(p => p.Category)
                .OrderByDescending(p => p.Createdat)
                .Take(count)
                .ToListAsync();
        }
        public async Task<List<Plant>> GetPlantsSortedAsync(string sortColumn, string sortOrder)
        {
            var query = _context.Plants
                .Include(p => p.Region)
                .Include(p => p.Category)
                .AsQueryable();
 
            switch (sortColumn)
            {
                case "Name":
                    query = sortOrder == "asc" ? query.OrderBy(p => p.Name) : query.OrderByDescending(p => p.Name);
                    break;
                case "Scientificname":
                    query = sortOrder == "asc" ? query.OrderBy(p => p.Scientificname) : query.OrderByDescending(p => p.Scientificname);
                    break;
                case "Createdat":
                    query = sortOrder == "asc" ? query.OrderBy(p => p.Createdat) : query.OrderByDescending(p => p.Createdat);
                    break;
                case "Regionname": // Sắp xếp theo tên vùng!
                    query = sortOrder == "asc"
                        ? query.OrderBy(p => p.Region != null ? p.Region.Regionname : "")
                        : query.OrderByDescending(p => p.Region != null ? p.Region.Regionname : "");
                    break;
                default:
                    query = sortOrder == "asc" ? query.OrderBy(p => p.Plantid) : query.OrderByDescending(p => p.Plantid);
                    break;
            }
 
            return await query.ToListAsync();
        }
 
        // public async Task<List<Plant>> FilterPlantsAsync(string? name, int? regionId, DateTime? fromDate, DateTime? toDate)
        // {
        //     var query = _context.Plants.AsQueryable();
 
        //     if (!string.IsNullOrEmpty(name))
        //         query = query.Where(p => p.Name.ToLower().Contains(name.ToLower()));
 
        //     if (regionId.HasValue && regionId > 0)
        //         query = query.Where(p => p.Regionid == regionId.Value);
 
        //     if (fromDate.HasValue)
        //         query = query.Where(p => p.Createdat >= fromDate.Value.Date);
 
        //     if (toDate.HasValue)
        //     {
        //         var endDate = toDate.Value.Date.AddDays(1).AddTicks(-1);
        //         query = query.Where(p => p.Createdat <= endDate);
        //     }
 
        //     return await query.ToListAsync();
        // }
 
        public async Task<List<Plant>> FilterPlantsAsync(string? name, int? regionId, DateTime? fromDate, DateTime? toDate)
        {
            var query = _context.Plants
                .Include(p => p.Region)
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
            {
                var keyword = name.Trim();
                query = query.Where(p => p.Name != null && EF.Functions.ILike(p.Name, $"%{keyword}%"));
            }

            if (regionId.HasValue && regionId > 0)
                query = query.Where(p => p.Regionid == regionId.Value);

            if (fromDate.HasValue)
                query = query.Where(p => p.Createdat.HasValue && p.Createdat.Value.Date >= fromDate.Value.Date);

            if (toDate.HasValue)
                query = query.Where(p => p.Createdat.HasValue && p.Createdat.Value.Date <= toDate.Value.Date);

            return await query
                .OrderByDescending(p => p.Createdat)
                .ToListAsync();
        }
        public async Task<(List<Plant> Plants, int TotalCount)> GetPlantsPagedAsync(
        string keyword, string region, string category, DateTime? datePlanted,
        int pageIndex, int pageSize)
        {
            var query = _context.Plants
                .Include(p => p.Region)
                .AsQueryable();
 
            if (!string.IsNullOrEmpty(keyword))
                query = query.Where(p => p.Name.Contains(keyword));
 
            if (!string.IsNullOrEmpty(region))
                query = query.Where(p => p.Regionid == int.Parse(region));
 
            if (!string.IsNullOrEmpty(category))
                query = query.Where(p => p.Categoryid == int.Parse(category));
 
 
 
            var totalCount = await query.CountAsync();
 
            var plants = await query
                .OrderBy(p => p.Name)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
 
            return (plants, totalCount);
        }
 
        public List<Plant> GetRecentPlants(int count)
        {
            throw new NotImplementedException();
        }
 
        public async Task<int> GetTotalPlantsAsync()
        {
            return await _context.Plants.CountAsync();
        }
 
        public async Task<Plantdetail> AddPlantDetailAsync(Plantdetail detail)
        {
            _context.Plantdetails.Add(detail);
            await _context.SaveChangesAsync();
            return detail;
        }
        public async Task<List<Plant>> GetAllAsync()
        {
            return await _context.Plants.ToListAsync();
        }
 
 
 
    }
}