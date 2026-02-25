using FinGuard.Application.Common.Interfaces;
using FinGuard.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace FinGuard.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountsController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateAccountDto request)
        {
            // Hesap Numarası (IBAN vb.) Service katmanında otomatik üretiliyor.
            var accountId = await _accountService.CreateAccountAsync(request);

            return Ok(new
            {
                Id = accountId,
                Message = "Hesap başarıyla açıldı. Hesap Numarası sistem tarafından üretildi."
            });
        }
    }
}