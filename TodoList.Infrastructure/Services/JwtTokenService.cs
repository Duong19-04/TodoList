using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using TodoList.Core.Constants;
using TodoList.Core.Entities;
using TodoList.Core.Interfaces;
using TodoList.SharedKernel.DTOs;

namespace TodoList.Infrastructure.Services
{
    public class JwtTokenService(IConfiguration configuration) : IJwtTokenService
    {
        public LoginResponse CreateToken(AppUser user)
        {
            var key = configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("Jwt:Key is not configured.");
            var expireMinutes = int.Parse(configuration["Jwt:ExpireMinutes"] ?? "60");
            var expiresAt = DateTime.UtcNow.AddMinutes(expireMinutes);

            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(
                [
                    new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                    new Claim(JwtRegisteredClaimNames.Email, user.Email),
                    new Claim(ApiConstants.CLAIM_ROLE, user.Role)
                ]),
                Issuer = configuration["Jwt:Issuer"],
                Audience = configuration["Jwt:Audience"],
                Expires = expiresAt,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                    SecurityAlgorithms.HmacSha256)
            };

            var token = new JsonWebTokenHandler().CreateToken(descriptor);

            return new LoginResponse
            {
                AccessToken = token,
                ExpiresAt = expiresAt
            };
        }
    }
}