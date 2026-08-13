using search.Models;

namespace search.Repositories
{
    public interface IAirportRepository
    {
        Task<IEnumerable<Airport>> GetAllAsync();
        Task<Airport?> GetByIdAsync(int id);
        Task<Airport> AddAsync(Airport airport);
        Task<Airport> UpdateAsync(Airport airport);
        Task DeleteAsync(Airport airport);
        Task<bool> ExistsAsync(int id);
    }
}
