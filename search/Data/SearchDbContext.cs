using Microsoft.EntityFrameworkCore;
using search.Models;

namespace search.Data
{
    public class SearchDbContext : DbContext
    {
        public SearchDbContext(DbContextOptions<SearchDbContext> options) : base(options) { }

        public DbSet<Airport> Airports { get; set; }
        public DbSet<Flight> Flights { get; set; }
        public DbSet<Fare> Fares { get; set; }
    }
}