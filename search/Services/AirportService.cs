using search.DTOs;
using search.Models;
using search.Repositories;
using Shared.Exceptions;

namespace search.Services
{
    public class AirportService : IAirportService
    {
        private readonly IAirportRepository _airportRepository;

        public AirportService(IAirportRepository airportRepository)
        {
            _airportRepository = airportRepository;
        }

        public async Task<IEnumerable<Airport>> GetAllAirportsAsync() =>
            await _airportRepository.GetAllAsync();

        public async Task<Airport?> GetAirportByIdAsync(int id) =>
            await _airportRepository.GetByIdAsync(id);

        public async Task<Airport> CreateAirportAsync(AirportDto dto)
        {
            if (await _airportRepository.ExistsAsync(dto.AirportId))
                throw new BusinessException($"Airport with ID {dto.AirportId} already exists.");

            var airport = new Airport
            {
                AirportId = dto.AirportId,
                AirportName = dto.AirportName,
                City = dto.City,
                Country = dto.Country
            };

            return await _airportRepository.AddAsync(airport);
        }

        public async Task<Airport> UpdateAirportAsync(int id, AirportDto dto)
        {
            var airport = await _airportRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Airport with ID {id} not found.");

            airport.AirportName = dto.AirportName;
            airport.City = dto.City;
            airport.Country = dto.Country;

            return await _airportRepository.UpdateAsync(airport);
        }

        public async Task DeleteAirportAsync(int id)
        {
            var airport = await _airportRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Airport with ID {id} not found.");

            await _airportRepository.DeleteAsync(airport);
        }
    }
}
