using System.Threading.Tasks;

namespace WebApplication2.Pages.BusinessService
{
    public interface IEmailService
    {
        Task<bool> SendPasswordResetEmailAsync(string email, string resetToken, string username);
    }
}
