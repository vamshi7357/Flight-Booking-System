using booking.DTOs;

namespace booking.Services
{
    public interface IPaymentService
    {
        Task<PaymentResponseDto> ProcessPaymentAsync(int bookingId, decimal amount);
    }
}
