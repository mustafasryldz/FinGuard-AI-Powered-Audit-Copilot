using FinGuard.Application.Common.Interfaces;
using FinGuard.Application.DTOs;
using Microsoft.AspNetCore.Authorization; // YENİ
using Microsoft.AspNetCore.Mvc;


namespace FinGuard.WebApi.Controllers
{
    [Authorize] // YENİ: ARTIK BU KONTROLÖRE SADECE TOKeni OLANLAR GİREBİLİR!
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionsController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpPost("transfer")]
        public async Task<IActionResult> Transfer([FromBody] TransferDto request)
        {
            try
            {
                // Artık bir sonuç (true/false) beklemiyoruz.
                // Eğer bu satır hata vermeden geçerse işlem başarılıdır.
                await _transactionService.TransferAsync(request);

                return Ok(new { Message = "Transfer işlemi başarıyla gerçekleştirildi." });
            }
            catch (Exception ex)
            {
                // Service katmanından fırlatılan "Yetersiz bakiye" vb. hataları burada yakalayıp 400 (Bad Request) dönüyoruz.
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}