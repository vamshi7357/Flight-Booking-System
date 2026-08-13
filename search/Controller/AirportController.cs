using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using search.DTOs;
using search.Services;
using Shared.Exceptions;

namespace search.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    [Produces("application/json")]
    public class AirportController : ControllerBase
    {
        private readonly IAirportService _airportService;

        public AirportController(IAirportService airportService)
        {
            _airportService = airportService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _airportService.GetAllAirportsAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                throw new ValidationException("Airport ID must be a positive integer.");
                
            var airport = await _airportService.GetAirportByIdAsync(id);
            if (airport == null)
                throw new NotFoundException($"Airport with ID {id} not found.");
                
            return Ok(airport);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AirportDto dto)
        {
            ValidateModelState();
            
            var airport = await _airportService.CreateAirportAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = airport.AirportId },
                new { message = "Airport created successfully.", airport });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] AirportDto dto)
        {
            ValidateModelState();
            
            if (id <= 0)
                throw new ValidationException("Airport ID must be a positive integer.");
                
            var airport = await _airportService.UpdateAirportAsync(id, dto);
            return Ok(new { message = "Airport updated successfully.", airport });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                throw new ValidationException("Airport ID must be a positive integer.");
                
            await _airportService.DeleteAirportAsync(id);
            return Ok(new { message = "Airport deleted successfully." });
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
