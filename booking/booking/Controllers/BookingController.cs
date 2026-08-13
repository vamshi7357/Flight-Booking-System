using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using booking.DTOs;
using booking.Services;
using System.Security.Claims;
using Shared.Exceptions;

namespace booking.Controllers
{
    [ApiController]
    [Route("api/booking")]
    [Authorize]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly ILogger<BookingController> _logger;

        public BookingController(IBookingService bookingService, ILogger<BookingController> logger)
        {
            _bookingService = bookingService;
            _logger = logger;
        }

        [HttpPost]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> CreateBooking([FromBody] CreateBookingDto dto)
        {
            ValidateModelState();
            
            var userId = GetUserId();
            if (userId == null) 
                throw new UnauthorizedException("Invalid or missing UserId in token.");

            var result = await _bookingService.CreateBookingAsync(dto, userId.Value);
            return Ok(result);
        }

        [HttpGet("user")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> GetUserBookings()
        {
            var userId = GetUserId();
            if (userId == null) 
                throw new UnauthorizedException("Invalid or missing UserId in token.");

            var bookings = await _bookingService.GetUserBookingsAsync(userId.Value);
            return Ok(bookings);
        }

        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllBookings()
        {
            var bookings = await _bookingService.GetAllBookingsAsync();
            return Ok(bookings);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetBooking(int id)
        {
            if (id <= 0)
                throw new ValidationException("Booking ID must be a positive integer.");
                
            var result = await _bookingService.GetBookingAsync(id);
            if (result == null)
                throw new NotFoundException($"Booking with ID {id} not found.");
                
            return Ok(result);
        }

        private int? GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;
            return int.TryParse(claim, out var id) ? id : null;
        }
        
        private void ValidateModelState()
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                throw new ValidationException(string.Join("; ", errors));
            }
        }
    }
}
