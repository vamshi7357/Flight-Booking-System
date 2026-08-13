using search.DTOs;
using search.Models;
using search.Repositories;
using Shared.Exceptions;

namespace search.Services
{
    public class FareService : IFareService
    {
        private readonly IFareRepository _fareRepository;

        public FareService(IFareRepository fareRepository)
        {
            _fareRepository = fareRepository;
        }

        public async Task<IEnumerable<Fare>> GetAllFaresAsync() =>
            await _fareRepository.GetAllAsync();

        public async Task<Fare?> GetFareByIdAsync(int id) =>
            await _fareRepository.GetByIdAsync(id);

        public async Task<IEnumerable<Fare>> GetFaresByFlightIdAsync(int flightId)
        {
            if (!await _fareRepository.FlightExistsAsync(flightId))
                throw new NotFoundException($"Flight with ID {flightId} not found.");

            return await _fareRepository.GetByFlightIdAsync(flightId);
        }

        public async Task<Fare> CreateFareAsync(FareDto dto)
        {
            if (!await _fareRepository.FlightExistsAsync(dto.FlightId))
                throw new NotFoundException($"Flight with ID {dto.FlightId} does not exist.");

            var fare = new Fare
            {
                Class = dto.Class,
                Price = dto.Price,
                FlightId = dto.FlightId
            };

            return await _fareRepository.AddAsync(fare);
        }

        public async Task<Fare> UpdateFareAsync(int id, FareDto dto)
        {
            var fare = await _fareRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Fare with ID {id} not found.");

            if (!await _fareRepository.FlightExistsAsync(dto.FlightId))
                throw new NotFoundException($"Flight with ID {dto.FlightId} does not exist.");

            fare.Class = dto.Class;
            fare.Price = dto.Price;
            fare.FlightId = dto.FlightId;

            return await _fareRepository.UpdateAsync(fare);
        }

        public async Task DeleteFareAsync(int id)
        {
            var fare = await _fareRepository.GetByIdAsync(id)
                ?? throw new NotFoundException($"Fare with ID {id} not found.");

            await _fareRepository.DeleteAsync(fare);
        }
    }
}
