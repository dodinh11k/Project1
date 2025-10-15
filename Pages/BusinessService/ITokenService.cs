using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebApplication2.Pages.BusinessService
{
    public interface ITokenService
    {
        Task<string> GenerateResetTokenAsync(string email);
        Task<bool> ValidateTokenAsync(string token);
        Task<string?> GetEmailByTokenAsync(string token);
        Task InvalidateTokenAsync(string token);
    }
}
