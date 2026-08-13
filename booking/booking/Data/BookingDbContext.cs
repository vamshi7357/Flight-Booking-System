using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using booking.Models;

namespace booking.Data
{
    public class BookingDbContext : DbContext
    {
        public BookingDbContext(DbContextOptions<BookingDbContext> options) : base(options)
        {
        }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Passenger> Passengers { get; set; }

    }
}