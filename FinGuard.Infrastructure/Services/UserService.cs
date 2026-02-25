using FinGuard.Application.Common.Interfaces;
using FinGuard.Application.DTOs;
using FinGuard.Domain.Entities;
using FinGuard.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration; // YENİ
using Microsoft.IdentityModel.Tokens; // YENİ
using System.IdentityModel.Tokens.Jwt; // YENİ
using System.Security.Claims; // YENİ
using System.Text; // YENİ


namespace FinGuard.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration; // YENİ: appsettings'i okumak için

        // Constructor'ı güncelle:
        public UserService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<Guid> CreateUserAsync(CreateUserDto request)
        {
            // ... (Burası mevcut kod, aynen kalacak) ...
            string autoCustomerNumber;
            do
            {
                var random = new Random();
                autoCustomerNumber = random.Next(10000000, 99999999).ToString();
            }
            while (await _context.Users.AnyAsync(u => u.CustomerNumber == autoCustomerNumber));

            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                CustomerNumber = autoCustomerNumber,
                PasswordHash = request.Password // Gerçekte bura hashlenir ama şimdilik düz tutuyoruz
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user.Id;
        }

        // YENİ: Login İşlemi ve Token Üretimi
        public async Task<string> LoginAsync(LoginDto request)
        {
            // 1. Kullanıcıyı Bul
            var user = await _context.Users.SingleOrDefaultAsync(u => u.Email == request.Email && u.PasswordHash == request.Password);

            if (user == null)
            {
                throw new Exception("E-posta veya şifre hatalı.");
            }

            // 2. Token İçin Kimlik (Claim) Oluştur
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, "Customer") // Şimdilik herkese Müşteri rolü veriyoruz
            };

            // 3. Şifreleme Anahtarını Al
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 4. Token'ı Oluştur
            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["JwtSettings:ExpiryMinutes"])),
                signingCredentials: creds
            );

            // 5. String olarak geri dön
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}