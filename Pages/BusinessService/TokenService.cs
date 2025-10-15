using System;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace WebApplication2.Pages.BusinessService
{
    public class TokenService : ITokenService
    {
        // In-memory storage for tokens (in production, consider using Redis or database)
        private static readonly ConcurrentDictionary<string, TokenInfo> _tokens = new();
        
        private class TokenInfo
        {
            public string Email { get; set; } = string.Empty;
            public DateTime Expiry { get; set; }
        }

        public async Task<string> GenerateResetTokenAsync(string email)
        {
            // Generate a 6-digit OTP code
            var otpCode = GenerateOTPCode();
            var expiry = DateTime.UtcNow.AddMinutes(10); // OTP expires in 10 minutes
            
            // Store token info
            _tokens[otpCode] = new TokenInfo
            {
                Email = email,
                Expiry = expiry
            };
            
            // Clean up expired tokens
            await CleanupExpiredTokensAsync();
            
            return otpCode;
        }

        public async Task<bool> ValidateTokenAsync(string token)
        {
            if (string.IsNullOrEmpty(token))
                return false;
                
            if (!_tokens.TryGetValue(token, out var tokenInfo))
                return false;
                
            // Check if token is expired
            if (tokenInfo.Expiry < DateTime.UtcNow)
            {
                _tokens.TryRemove(token, out _);
                return false;
            }
            
            return true;
        }

        public async Task<string?> GetEmailByTokenAsync(string token)
        {
            if (string.IsNullOrEmpty(token))
                return null;
                
            if (!_tokens.TryGetValue(token, out var tokenInfo))
                return null;
                
            // Check if token is expired
            if (tokenInfo.Expiry < DateTime.UtcNow)
            {
                _tokens.TryRemove(token, out _);
                return null;
            }
            
            return tokenInfo.Email;
        }

        public async Task InvalidateTokenAsync(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                _tokens.TryRemove(token, out _);
            }
        }

        private string GenerateOTPCode()
        {
            using var rng = RandomNumberGenerator.Create();
            var randomBytes = new byte[4];
            rng.GetBytes(randomBytes);
            var randomNumber = BitConverter.ToUInt32(randomBytes, 0);
            return (randomNumber % 1000000).ToString("D6"); // 6-digit code
        }

        private async Task CleanupExpiredTokensAsync()
        {
            var expiredTokens = new List<string>();
            
            foreach (var kvp in _tokens)
            {
                if (kvp.Value.Expiry < DateTime.UtcNow)
                {
                    expiredTokens.Add(kvp.Key);
                }
            }
            
            foreach (var token in expiredTokens)
            {
                _tokens.TryRemove(token, out _);
            }
        }
    }
}
