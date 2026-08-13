using Microsoft.EntityFrameworkCore;
using search.Data;
using search.Models;

namespace search.Repositories
{
    public class AirportRepository : IAirportRepository
    {
        private readonly SearchDbContext _context;

        public AirportRepository(SearchDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Airport>> GetAllAsync() =>
            await _context.Airports.ToListAsync();

        public async Task<Airport?> GetByIdAsync(int id) =>
            await _context.Airports.FindAsync(id);

        public async Task<Airport> AddAsync(Airport airport)
        {
            _context.Airports.Add(airport);
            await _context.SaveChangesAsync();
            return airport;
        }

        public async Task<Airport> UpdateAsync(Airport airport)
        {
            _context.Airports.Update(airport);
            await _context.SaveChangesAsync();
            return airport;
        }

        public async Task DeleteAsync(Airport airport)
        {
            _context.Airports.Remove(airport);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id) =>
            await _context.Airports.AnyAsync(a => a.AirportId == id);
    }
}
