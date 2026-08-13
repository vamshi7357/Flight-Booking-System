using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using check_in.DTOs;
using check_in.Models;
using check_in.Repositories;
using check_in.Services;
using Shared.Exceptions;

namespace check_in.Controllers
{
    [ApiController]
    [Route("api/checkin")]
    [Authorize]
    public class CheckInController : ControllerBase
    {
        private readonly ICheckInService _checkInService;
        private readonly ICheckInRepository _checkInRepo;
        private readonly ILogger<CheckInController> _logger;

        public CheckInController(ICheckInService checkInService, ICheckInRepository checkInRepo, ILogger<CheckInController> logger)
        {
            _checkInService = checkInService;
            _checkInRepo = checkInRepo;
            _logger = logger;
        }

        [HttpPost]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> CheckIn([FromBody] CheckInRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(request.PNR))
                throw new ValidationException("PNR is required for check-in.");

            var result = await _checkInService.CheckInAsync(request);
            return Ok(result);
        }

        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var checkIns = await _checkInRepo.GetAllAsync();
            return Ok(checkIns);
        }

        [HttpGet("user")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> GetUserCheckIns([FromQuery] int bookingId)
        {
            if (bookingId <= 0)
                throw new ValidationException("BookingId query parameter must be a positive integer.");

            var checkIns = await _checkInRepo.GetByBookingIdAsync(bookingId);
            return Ok(checkIns);
        }
    }
}
