using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MedTrack.ServicesAbstraction.Security;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MedTrack.Services.Security
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly IConfiguration _configuration;

        public JwtTokenService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(string userId, string identifier, string role)
        {
            // 1. جلب بيانات الـ JWT من ملف الـ appsettings.json
            var jwtKey = _configuration["Jwt:Key"] ?? "SuperSecretKeyHerePleaseMakeItLongEnough1234567890!";
            var jwtIssuer = _configuration["Jwt:Issuer"];
            var jwtAudience = _configuration["Jwt:Audience"];

            // 2. بناء الـ Claims الأساسية والموحدة لكل الأدوار (دكتور / مريض / معمل)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Name, identifier),
                new Claim(ClaimTypes.Role, role), // 👈 السطر ده خطير ومهم جداً عشان الـ [Authorize(Roles = "...")] يشتغل صح في الـ Controllers
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // 3. تجهيز الـ Signing Key والـ Credentials للتشفير
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 4. تحديد تاريخ انتهاء التوكن (مثلاً بعد 7 أيام أو حسب رغبتك)
            var expires = DateTime.UtcNow.AddDays(7);

            // 5. توليد التوكن
            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );

            // 6. تحويل التوكن لـ string مقروء وجاهز للإرسال للـ Swagger أو الـ UI
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}