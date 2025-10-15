using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication2.Models;
namespace WebApplication2.Pages.BusinessService
{
    public interface IDashboardService
    {
        Task<(List<User> Users, List<Plant> Plants, List<Plantreview> Reviews, List<Message> Messages)> GetAllForReportAsync();
    }
 
 
}