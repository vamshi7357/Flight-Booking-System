using search.DTOs;
using search.Models;
using search.Repositories;
using Shared.Exceptions;

namespace search.Services
{
    public class FlightService : IFlightService
    {
        private readonly IFlightRepository _flightRepository;

        public FlightService(IFlightRepository flightRepository)
        {
            _flightRepository = flightRepository;
        }

        public async Task<IEnumerable<Flight>> GetAllFlightsAsync() =>
            await _flightRepository.GetAllAsync();

        public async Task<Flight?> GetFlightByIdAsync(int id) =>
            await _flightRepository.GetByIdAsync(id);

        public async Task<IEnumerable<Flight>> SearchFlightsAsync(string source, string destination, DateTime date) =>
            await _flightRepository.SearchAsync(source, destination, date);

        public async Task<Flight> CreateFlightAsync(FlightDto dto)
        {
            if (dto.Source.Equals(dto.Destination, StringComparison.OrdinalIgnoreCase))
                throw new ValidationException("Source and destination cannot be the same.");

            if (dto.DateOfJourney.Date < DateTime.UtcNow.Date)
                throw new ValidationException("Date of journey cannot be in the past.");

            if (!await _flightRepository.AirportExistsAsync(dto.AirportId))
                throw new NotFoundException($"Airport with ID {dto.AirportId} does not exist.");

            if (dto.TotalSeats <= 0)
                throw new ValidationException("TotalSeats must be greater than 0.");

            var flight = new Flight
            {
                AirLine = dto.AirLine,
                Source = dto.Source,
                Destination = dto.Destination,
                AirportId = dto.AirportId,
                DateOfJourney = dto.DateOfJourney,
                TotalSeats = dto.TotalSeats,
                AvailableSeats = dto.TotalSeats
            };

            return await _flightRepository.AddAsync(flight);
        }

        public async Task<Flight> UpdateFlightAsync(int id, FlightDto dto)
        {
            var flight = await _flightRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Flight with ID {id} not found.");

            if (dto.Source.Equals(dto.Destination, StringComparison.OrdinalIgnoreCase))
                throw new ValidationException("Source and destination cannot be the same.");

            if (dto.DateOfJourney.Date < DateTime.UtcNow.Date)
                throw new ValidationException("Date of journey cannot be in the past.");

            if (!await _flightRepository.AirportExistsAsync(dto.AirportId))
                throw new NotFoundException($"Airport with ID {dto.AirportId} does not exist.");

            flight.AirLine = dto.AirLine;
            flight.Source = dto.Source;
            flight.Destination = dto.Destination;
            flight.AirportId = dto.AirportId;
            flight.DateOfJourney = dto.DateOfJourney;
            if (dto.TotalSeats > 0)
            {
                flight.TotalSeats = dto.TotalSeats;
                flight.AvailableSeats = dto.TotalSeats;
            }

            return await _flightRepository.UpdateAsync(flight);
        }

        public async Task DeleteFlightAsync(int id)
        {
            var flight = await _flightRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Flight with ID {id} not found.");

            await _flightRepository.DeleteAsync(flight);
        }
    }
}
