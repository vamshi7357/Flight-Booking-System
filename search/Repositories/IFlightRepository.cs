using search.Models;

namespace search.Repositories
{
    public interface IFlightRepository
    {
        Task<IEnumerable<Flight>> GetAllAsync();
        Task<Flight?> GetByIdAsync(int id);
        Task<IEnumerable<Flight>> SearchAsync(string source, string destination, DateTime date);
        Task<Flight> AddAsync(Flight flight);
        Task<Flight> UpdateAsync(Flight flight);
        Task DeleteAsync(Flight flight);
        Task<bool> AirportExistsAsync(int airportId);
    }
}
