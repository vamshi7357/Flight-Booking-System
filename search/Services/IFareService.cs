using search.DTOs;
using search.Models;

namespace search.Services
{
    public interface IFareService
    {
        Task<IEnumerable<Fare>> GetAllFaresAsync();
        Task<Fare?> GetFareByIdAsync(int id);
        Task<IEnumerable<Fare>> GetFaresByFlightIdAsync(int flightId);
        Task<Fare> CreateFareAsync(FareDto dto);
        Task<Fare> UpdateFareAsync(int id, FareDto dto);
        Task DeleteFareAsync(int id);
    }
}
