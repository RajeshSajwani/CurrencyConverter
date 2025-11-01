using CurrencyConvereter.Interface;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyConvereter.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CurrencyController : ControllerBase
    {


        private readonly ICurrencyService _currencyService;
        private readonly ILogger<CurrencyController> _logger;

        public CurrencyController(ICurrencyService currencyService, ILogger<CurrencyController> logger)
        {
            _currencyService = currencyService;
            _logger = logger;
        }

        // GET /convert?sourceCurrency=USD&targetCurrency=INR&amount=100
        [HttpGet("/convert")]
        [ProducesResponseType(StatusCodes.Status200OK)]        // Success
        [ProducesResponseType(StatusCodes.Status400BadRequest)] // Validation Error
        [ProducesResponseType(StatusCodes.Status404NotFound)]   // Rate not found
        [ProducesResponseType(StatusCodes.Status500InternalServerError)] //Server Error
        public IActionResult Convert(string? sourceCurrency, [FromQuery] string? targetCurrency, decimal? amount)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(sourceCurrency) || string.IsNullOrWhiteSpace(targetCurrency) || amount == null)
            {
                return  BadRequest(new { message = "Missing required query parameters. Please provide sourceCurrency, targetCurrency and amount." });
            }

            if (amount <= 0)
            {
                return BadRequest(new
                {
                    message = "Amount must be greater than zero."
                });
            }

            try
            {
                var result = _currencyService.Convert(sourceCurrency.Trim().ToUpperInvariant(), targetCurrency.Trim().ToUpperInvariant(), amount.Value);
                _logger.LogInformation("Converted {Amount} {Source} to {ConvertedAmount} {Target} using rate {Rate}",
                    amount, sourceCurrency, result.ConvertedAmount, targetCurrency, result.ExchangeRate);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during conversion");
                // Avoid exposing internal error details
                return StatusCode(500, new { Message = "An unexpected error occurred." });
            }
        }
    }
}
