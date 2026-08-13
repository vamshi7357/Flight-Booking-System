using Microsoft.EntityFrameworkCore;
using search.Data;
using search.Models;

namespace search.Repositories
{
    public class FareRepository : IFareRepository
    {
        private readonly SearchDbContext _context;

        public FareRepository(SearchDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Fare>> GetAllAsync() =>
            await _context.Fares.Include(f => f.Flight).ToListAsync();

        public async Task<Fare?> GetByIdAsync(int id) =>
            await _context.Fares.Include(f => f.Flight).FirstOrDefaultAsync(f => f.FareId == id);

        public async Task<IEnumerable<Fare>> GetByFlightIdAsync(int flightId) =>
            await _context.Fares.Where(f => f.FlightId == flightId).ToListAsync();

        public async Task<Fare> AddAsync(Fare fare)
        {
            _context.Fares.Add(fare);
            await _context.SaveChangesAsync();
            return fare;
        }

        public async Task<Fare> UpdateAsync(Fare fare)
        {
            _context.Fares.Update(fare);
            await _context.SaveChangesAsync();
            return fare;
        }

        public async Task DeleteAsync(Fare fare)
        {
            _context.Fares.Remove(fare);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> FlightExistsAsync(int flightId) =>
            await _context.Flights.AnyAsync(f => f.FlightId == flightId);
    }
}
