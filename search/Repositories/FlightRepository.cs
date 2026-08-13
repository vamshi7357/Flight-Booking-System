using Microsoft.EntityFrameworkCore;
using search.Data;
using search.Models;

namespace search.Repositories
{
    public class FlightRepository : IFlightRepository
    {
        private readonly SearchDbContext _context;

        public FlightRepository(SearchDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Flight>> GetAllAsync() =>
            await _context.Flights.Include(f => f.Airport).Include(f => f.Fares).ToListAsync();

        public async Task<Flight?> GetByIdAsync(int id) =>
            await _context.Flights.Include(f => f.Airport).Include(f => f.Fares)
                .FirstOrDefaultAsync(f => f.FlightId == id);

        public async Task<IEnumerable<Flight>> SearchAsync(string source, string destination, DateTime date) =>
            await _context.Flights.Include(f => f.Airport).Include(f => f.Fares)
                .Where(f => f.Source.ToLower() == source.ToLower() &&
                            f.Destination.ToLower() == destination.ToLower() &&
                            f.DateOfJourney.Date == date.Date)
                .ToListAsync();

        public async Task<Flight> AddAsync(Flight flight)
        {
            _context.Flights.Add(flight);
            await _context.SaveChangesAsync();
            return flight;
        }

        public async Task<Flight> UpdateAsync(Flight flight)
        {
            _context.Flights.Update(flight);
            await _context.SaveChangesAsync();
            return flight;
        }

        public async Task DeleteAsync(Flight flight)
        {
            _context.Flights.Remove(flight);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> AirportExistsAsync(int airportId) =>
            await _context.Airports.AnyAsync(a => a.AirportId == airportId);
    }
}
