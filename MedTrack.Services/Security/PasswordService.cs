using MedTrack.ServicesAbstraction.Security; 
using System;
using BCryptCrypto = BCrypt.Net.BCrypt; 

namespace MedTrack.Services.Security
{
    public class PasswordService : IPasswordService // 👈 وراثة من الـ Interface لضمان عمل الـ Dependency Injection صح
    {
        // 1️⃣ ميثود تشفير الباسورد وتحويله إلى Hash
        public string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password)) return string.Empty;

            // نداء مباشر للمكتبة المشفرة عن طريق الـ Alias 🔒
            return BCryptCrypto.HashPassword(password);
        }

        // 2️⃣ ميثود التحقق من تطابق الباسورد المكتوب مع الـ Hash المتسيف في الداتابيز
        public bool VerifyPassword(string password, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(passwordHash))
                return false;

            try
            {
                // مقارنة الباسورد المقروء بالـ Hash المشفر
                return BCryptCrypto.Verify(password, passwordHash);
            }
            catch
            {
                return false; // لو الـ Hash فيه مشكلة أو مفروم ميرميش Exception يوقع السيرفر
            }
        }
    }
}