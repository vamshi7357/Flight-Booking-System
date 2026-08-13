using Microsoft.EntityFrameworkCore;
using check_in.Data;
using check_in.Models;

namespace check_in.Repositories
{
    public class CheckInRepository : ICheckInRepository
    {
        private readonly CheckInDbContext _context;

        public CheckInRepository(CheckInDbContext context)
        {
            _context = context;
        }

        public async Task<List<CheckIn>> CreateBulkAsync(List<CheckIn> checkIns)
        {
            _context.CheckIns.AddRange(checkIns);
            await _context.SaveChangesAsync();
            return checkIns;
        }

        public async Task<bool> AlreadyCheckedInAsync(int bookingId) =>
            await _context.CheckIns.AnyAsync(c => c.BookingId == bookingId);

        public async Task<List<CheckIn>> GetAllAsync() =>
            await _context.CheckIns.ToListAsync();

        public async Task<List<CheckIn>> GetByBookingIdAsync(int bookingId) =>
            await _context.CheckIns.Where(c => c.BookingId == bookingId).ToListAsync();
    }
}
