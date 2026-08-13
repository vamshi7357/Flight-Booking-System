using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using search.DTOs;
using search.Models;
using search.Services;
using Shared.Exceptions;

namespace search.Controller
{
    [ApiController]
    [Route("api/Search/Flight")]
    [Produces("application/json")]
    public class FlightController : ControllerBase
    {
        private readonly IFlightService _flightService;

        public FlightController(IFlightService flightService)
        {
            _flightService = flightService;
        }

        /// <summary>Get flight by ID</summary>
        [HttpGet("{id}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(Flight), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                throw new ValidationException("Flight ID must be a positive integer.");
                
            var flight = await _flightService.GetFlightByIdAsync(id);
            if (flight == null)
                throw new NotFoundException($"Flight with ID {id} not found.");

            return Ok(flight);
        }

        /// <summary>Add a new flight (Admin only)</summary>
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(Flight), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] FlightDto dto)
        {
            ValidateModelState();

            var flight = await _flightService.CreateFlightAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = flight.FlightId },
                new { message = "Flight created successfully.", flight });
        }

        /// <summary>Update a flight (Admin only)</summary>
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(Flight), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(int id, [FromBody] FlightDto dto)
        {
            ValidateModelState();
            
            if (id <= 0)
                throw new ValidationException("Flight ID must be a positive integer.");

            var flight = await _flightService.UpdateFlightAsync(id, dto);
            return Ok(new { message = "Flight updated successfully.", flight });
        }

        /// <summary>Delete a flight (Admin only)</summary>
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                throw new ValidationException("Flight ID must be a positive integer.");
                
            await _flightService.DeleteFlightAsync(id);
            return Ok(new { message = "Flight deleted successfully." });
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
