using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using WebApplication2.Data; // namespace chứa ApplicationDbContext, sửa cho đúng của bạn
using WebApplication2.Models; // namespace chứa model Users
 
namespace WebApplication2.Pages.Admin
{
   
 
    using Microsoft.AspNetCore.Mvc.RazorPages;
    using WebApplication2.Models;
 
    public class _AdminSideBarModel : PageModel
    {
        private readonly AppDbContext _db;
 
        public _AdminSideBarModel(AppDbContext db)
        {
            _db = db;
        }
 
        public string FullName { get; set; }
        public string UserAvatarUrl { get; set; }
 
        public void OnGet()
        {
            if (User.Identity.IsAuthenticated)
            {
                FullName = User.FindFirst("Fullname")?.Value ?? "Khách";
                UserAvatarUrl = string.IsNullOrEmpty(User.FindFirst("Avatar")?.Value)
                    ? "/images/default-avatar.png"
                    : User.FindFirst("Avatar")?.Value;
            }
            else
            {
                FullName = "Khách";
                UserAvatarUrl = "/images/default-avatar.png";
            }
        }
    }
}