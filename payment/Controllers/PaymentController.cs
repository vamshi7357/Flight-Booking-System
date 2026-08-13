using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using payment.DTOs;
using payment.Services;
using System.Security.Claims;
using Shared.Exceptions;

namespace payment.Controllers
{
    [ApiController]
    [Route("api/payment")]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(IPaymentService paymentService, ILogger<PaymentController> logger)
        {
            _paymentService = paymentService;
            _logger = logger;
        }

        [HttpPost("process")]
        [AllowAnonymous]
        public async Task<IActionResult> Process([FromBody] PaymentRequestDto request)
        {
            if (request.BookingId <= 0)
                throw new ValidationException("BookingId must be a positive integer.");

            if (request.Amount <= 0)
                throw new ValidationException("Amount must be greater than 0.");

            var result = await _paymentService.ProcessAsync(request);
            return Ok(result);
        }

        [HttpGet("pnr/{pnr}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetByPnr(string pnr)
        {
            if (string.IsNullOrWhiteSpace(pnr))
                throw new ValidationException("PNR is required.");
                
            var result = await _paymentService.GetByPnrAsync(pnr);
            if (result == null)
                throw new NotFoundException($"No payment found for PNR {pnr}.");
                
            return Ok(result);
        }

        [HttpGet("user")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> GetUserPayment([FromQuery] int bookingId)
        {
            if (bookingId <= 0)
                throw new ValidationException("BookingId query parameter must be a positive integer.");

            var result = await _paymentService.GetByBookingIdAsync(bookingId);
            if (result == null)
                throw new NotFoundException($"No payment found for BookingId {bookingId}.");
                
            return Ok(result);
        }

        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _paymentService.GetAllAsync();
            return Ok(result);
        }
    }
}
