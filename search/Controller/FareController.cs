using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using search.DTOs;
using search.Models;
using search.Services;
using Shared.Exceptions;

namespace search.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    [Produces("application/json")]
    public class FareController : ControllerBase
    {
        private readonly IFareService _fareService;

        public FareController(IFareService fareService)
        {
            _fareService = fareService;
        }

        /// <summary>Get all fares (Admin only)</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Fare>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var fares = await _fareService.GetAllFaresAsync();
            return Ok(fares);
        }

        /// <summary>Get fare by ID (Admin only)</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Fare), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                throw new ValidationException("Fare ID must be a positive integer.");

            var fare = await _fareService.GetFareByIdAsync(id);
            if (fare == null)
                throw new NotFoundException($"Fare with ID {id} not found.");

            return Ok(fare);
        }

        /// <summary>Get all fares for a specific flight</summary>
        [HttpGet("flight/{flightId}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<Fare>), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetByFlight(int flightId)
        {
            if (flightId <= 0)
                throw new ValidationException("Flight ID must be a positive integer.");

            var fares = await _fareService.GetFaresByFlightIdAsync(flightId);
            return Ok(fares);
        }

        /// <summary>Add a new fare (Admin only)</summary>
        [HttpPost]
        [ProducesResponseType(typeof(Fare), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] FareDto dto)
        {
            ValidateModelState();

            var fare = await _fareService.CreateFareAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = fare.FareId },
                new { message = "Fare created successfully.", fare });
        }

        /// <summary>Update a fare (Admin only)</summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(Fare), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(int id, [FromBody] FareDto dto)
        {
            ValidateModelState();

            if (id <= 0)
                throw new ValidationException("Fare ID must be a positive integer.");

            var fare = await _fareService.UpdateFareAsync(id, dto);
            return Ok(new { message = "Fare updated successfully.", fare });
        }

        // Delete a fare (Admin only)
        [HttpDelete("{id}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                throw new ValidationException("Fare ID must be a positive integer.");

            await _fareService.DeleteFareAsync(id);
            return Ok(new { message = "Fare deleted successfully." });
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
