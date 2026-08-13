using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using search.Services;
using Shared.Exceptions;

namespace search.Controller
{
    [ApiController]
    [Route("api/Search")]
    [Produces("application/json")]
    public class SearchController : ControllerBase
    {
        private readonly IFlightService _flightService;

        public SearchController(IFlightService flightService)
        {
            _flightService = flightService;
        }

        /// <summary>Get all flights (User and Admin)</summary>
        [HttpGet("all")]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            var flights = await _flightService.GetAllFlightsAsync();
            return Ok(flights);
        }

        /// <summary>Search flights by source, destination and date (User and Admin)</summary>
        [HttpGet("flights")]
        [Authorize]
        public async Task<IActionResult> SearchFlights([FromQuery] string source, [FromQuery] string destination, [FromQuery] DateTime date)
        {
            if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(destination))
                throw new ValidationException("Source and destination are required for flight search.");

            var flights = await _flightService.SearchFlightsAsync(source, destination, date);
            if (!flights.Any())
                throw new NotFoundException($"No flights found from {source} to {destination} on {date:yyyy-MM-dd}.");

            var result = flights.Select(f => new
            {
                f.FlightId,
                f.AirLine,
                f.Source,
                f.Destination,
                f.DateOfJourney,
                f.TotalSeats,
                f.AvailableSeats,
                Status = f.AvailableSeats == 0 ? "Flight Full" : "Available",
                f.Airport,
                f.Fares
            });

            return Ok(result);
        }
    }
}
