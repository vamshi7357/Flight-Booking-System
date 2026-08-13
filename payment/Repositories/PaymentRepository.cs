using Microsoft.EntityFrameworkCore;
using payment.Data;
using payment.Models;

namespace payment.Repositories
{
    public interface IPaymentRepository
    {
        Task<Payment> CreateAsync(Payment payment);
        Task<Payment?> GetByPnrAsync(string pnr);
        Task<Payment?> GetByBookingIdAsync(int bookingId);
        Task<List<Payment>> GetAllAsync();
    }

    public class PaymentRepository : IPaymentRepository
    {
        private readonly PaymentDbContext _context;

        public PaymentRepository(PaymentDbContext context)
        {
            _context = context;
        }

        public async Task<Payment> CreateAsync(Payment payment)
        {
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
            return payment;
        }

        public async Task<Payment?> GetByPnrAsync(string pnr) =>
            await _context.Payments.FirstOrDefaultAsync(p => p.PNR == pnr);

        public async Task<Payment?> GetByBookingIdAsync(int bookingId) =>
            await _context.Payments.FirstOrDefaultAsync(p => p.BookingId == bookingId);

        public async Task<List<Payment>> GetAllAsync() =>
            await _context.Payments.ToListAsync();
    }
}
