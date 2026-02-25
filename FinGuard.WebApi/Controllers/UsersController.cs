using FinGuard.Application.Common.Interfaces;
using FinGuard.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace FinGuard.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserDto request)
        {
            // Artık CustomerNumber'ı biz vermiyoruz, Service arkada üretiyor.
            var userId = await _userService.CreateUserAsync(request);

            return Ok(new
            {
                Id = userId,
                Message = "Müşteri kaydı başarıyla oluşturuldu. Müşteri Numarası sistem tarafından atandı."
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto request)
        {
            try
            {
                var token = await _userService.LoginAsync(request);
                return Ok(new { Token = token });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
        }
    }
}