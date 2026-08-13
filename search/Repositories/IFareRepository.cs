using search.Models;

namespace search.Repositories
{
    public interface IFareRepository
    {
        Task<IEnumerable<Fare>> GetAllAsync();
        Task<Fare?> GetByIdAsync(int id);
        Task<IEnumerable<Fare>> GetByFlightIdAsync(int flightId);
        Task<Fare> AddAsync(Fare fare);
        Task<Fare> UpdateAsync(Fare fare);
        Task DeleteAsync(Fare fare);
        Task<bool> FlightExistsAsync(int flightId);
    }
}
