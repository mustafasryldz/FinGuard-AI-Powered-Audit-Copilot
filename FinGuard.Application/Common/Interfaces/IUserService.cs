using FinGuard.Application.DTOs;

namespace FinGuard.Application.Common.Interfaces
{
    public interface IUserService
    {
        // Geriye oluşturulan User'ın ID'sini dönsün
        Task<Guid> CreateUserAsync(CreateUserDto request);

        Task<string> LoginAsync(LoginDto request);
    }
}
