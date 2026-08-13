using Microsoft.EntityFrameworkCore;
using booking.Data;
using booking.DTOs;
using booking.Models;

namespace booking.Repositories
{
    public interface IBookingRepository
    {
        Task<Booking> CreateAsync(Booking booking);
        Task<Booking?> GetByIdAsync(int bookingId);
        Task<List<Booking>> GetByUserIdAsync(int userId);
        Task<List<Booking>> GetAllAsync();
        Task UpdateStatusAsync(int bookingId, string status);
        Task<bool> IsDuplicateBookingAsync(int userId, int flightId, List<PassengerRequestDto> passengers);
        Task<Passenger?> FindPassengerAsync(string firstName, string lastName, int age, string gender);
    }

    public class BookingRepository : IBookingRepository
    {
        private readonly BookingDbContext _context;

        public BookingRepository(BookingDbContext context)
        {
            _context = context;
        }

        public async Task<Booking> CreateAsync(Booking booking)
        {
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();
            return booking;
        }

        public async Task<Booking?> GetByIdAsync(int bookingId) =>
            await _context.Bookings.Include(b => b.Passengers).FirstOrDefaultAsync(b => b.BookingId == bookingId);

        public async Task<List<Booking>> GetByUserIdAsync(int userId) =>
            await _context.Bookings.Include(b => b.Passengers).Where(b => b.UserId == userId).ToListAsync();

        public async Task<List<Booking>> GetAllAsync() =>
            await _context.Bookings.Include(b => b.Passengers).ToListAsync();

        public async Task UpdateStatusAsync(int bookingId, string status)
        {
            await _context.Bookings
                .Where(b => b.BookingId == bookingId)
                .ExecuteUpdateAsync(s => s.SetProperty(b => b.BookingStatus, status));
        }

        public async Task<bool> IsDuplicateBookingAsync(int userId, int flightId, List<PassengerRequestDto> passengers)
        {
            var existingBookings = await _context.Bookings
                .Include(b => b.Passengers)
                .Where(b => b.UserId == userId && b.FlightId == flightId && b.BookingStatus != "FAILED")
                .ToListAsync();

            foreach (var booking in existingBookings)
            {
                if (booking.Passengers.Count != passengers.Count) continue;

                var allMatch = passengers.All(p =>
                    booking.Passengers.Any(ep =>
                        ep.FirstName.Equals(p.FirstName, StringComparison.OrdinalIgnoreCase) &&
                        ep.LastName.Equals(p.LastName, StringComparison.OrdinalIgnoreCase) &&
                        ep.Age == p.Age &&
                        ep.Gender.Equals(p.Gender, StringComparison.OrdinalIgnoreCase)));

                if (allMatch) return true;
            }

            return false;
        }

        public async Task<Passenger?> FindPassengerAsync(string firstName, string lastName, int age, string gender) =>
            await _context.Passengers.FirstOrDefaultAsync(p =>
                p.FirstName.ToLower() == firstName.ToLower() &&
                p.LastName.ToLower() == lastName.ToLower() &&
                p.Age == age &&
                p.Gender.ToLower() == gender.ToLower());
    }
}
