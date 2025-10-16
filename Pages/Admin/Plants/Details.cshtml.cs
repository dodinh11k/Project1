using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;
using WebApplication2.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Authorization;
using System.Collections.ObjectModel;
 
namespace WebApplication2.Pages.Admin.Plants
{
    [Authorize]
    public class DetailsModel : PageModel
    {
        private readonly AppDbContext _context;
 
        public DetailsModel(AppDbContext context)
        {
            _context = context;
        }
 
        [BindProperty]
        public Plantreview NewReview { get; set; }
        public Plant Plant { get; set; }
        public Dictionary<int, int> ReviewLikeCounts { get; set; } = new Dictionary<int, int>();
        [TempData]
        public string Message { get; set; }  // Biến TempData để truyền thông báo
 
 
 
        // Lấy thông tin người dùng từ Claims
        public string FullName => User.FindFirst("Fullname")?.Value;
        public string UserName => User.Identity.IsAuthenticated ? User.Identity.Name : null;
        public int? UserId
        {
            get
            {
                var userIdClaim = User.FindFirst("UserId")?.Value;
                if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out var id))
                    return id;
                return null;
            }
        }
        public string Role => User.Identity.IsAuthenticated ? User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value : null;
        public string Avatar
        {
            get
            {
                if (User.Identity.IsAuthenticated)
                {
                    var avatar = User.FindFirst("Avatar")?.Value;
                    return string.IsNullOrWhiteSpace(avatar) ? "/images/default-avatar.png" : avatar;
                }
                return "/images/default-avatar.png";
            }
        }
 
        public List<Plant> RelatedPlants { get; set; } = new List<Plant>();
 
        public async Task<IActionResult> OnGetAsync(int id)
        {
            Plant = await _context.Plants
                .Include(p => p.Category)
                .Include(p => p.Region)
                .Include(p => p.Plantdetails)
                .Include(p => p.Plantreviews)
                .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(m => m.Plantid == id);
            if (Plant == null)
            {
                return NotFound();
            }

            // Đếm like theo từng review
            if (Plant.Plantreviews != null && Plant.Plantreviews.Any())
            {
                var reviewIds = Plant.Plantreviews.Select(r => r.Reviewid).ToList();
                ReviewLikeCounts = await _context.Reviewlikes
                    .Where(l => reviewIds.Contains(l.Reviewid))
                    .GroupBy(l => l.Reviewid)
                    .Select(g => new { ReviewId = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.ReviewId, x => x.Count);
            }
 
            RelatedPlants = await _context.Plants
                .Include(p => p.Region)
                .Where(p => p.Plantid != id && p.Categoryid == Plant.Categoryid)
                .OrderBy(r => Guid.NewGuid())
                .Take(6)
                .ToListAsync();
 
            if (RelatedPlants.Count < 6)
            {
                var morePlants = await _context.Plants
                    .Include(p => p.Region)
                    .Where(p => p.Plantid != id && p.Categoryid != Plant.Categoryid)
                    .OrderBy(r => Guid.NewGuid())
                    .Take(6 - RelatedPlants.Count)
                    .ToListAsync();
 
                RelatedPlants.AddRange(morePlants);
            }
            return Page();
        }
 
        public async Task<IActionResult> OnPostReviewAsync(int id)
        {
            var plant = await _context.Plants.FirstOrDefaultAsync(p => p.Plantid == id);
            if (plant == null) return NotFound();
 
            // Lấy UserId từ Claims
            if (UserId == null)
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để đánh giá.";
                return RedirectToPage(new { id });
            }
 
            var review = new Plantreview
            {
                Plantid = id,
                Userid = UserId.Value,
                Rating = NewReview.Rating,
                Comment = NewReview.Comment,
                Createdat = DateTime.Now
            };
 
            _context.Plantreviews.Add(review);
            await _context.SaveChangesAsync();
 
            var ratings = _context.Plantreviews.Where(r => r.Plantid == id);
            plant.Ratingcount = ratings.Count();
            var avgDouble = ratings.Any() ? ratings.Average(r => r.Rating) : 0.0;
            plant.Avgrating = Math.Round((decimal)avgDouble, 2);
            await _context.SaveChangesAsync();

            // Broadcast review created qua NotificationHub
            try
            {
                var hub = HttpContext.RequestServices
                    .GetService(typeof(Microsoft.AspNetCore.SignalR.IHubContext<WebApplication2.Hubs.NotificationHub>))
                    as Microsoft.AspNetCore.SignalR.IHubContext<WebApplication2.Hubs.NotificationHub>;
                if (hub != null)
                {
                    await hub.Clients.All.SendCoreAsync(
                        "ReviewCreated",
                        new object[] { new { plantId = id, rating = review.Rating, comment = review.Comment, userId = review.Userid } }
                    );
                }
            }
            catch { }

            TempData["Message"] = "Đánh giá thành công";
            return RedirectToPage(new { id });
        }
    }
}