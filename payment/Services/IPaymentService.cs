using payment.DTOs;

namespace payment.Services
{
    public interface IPaymentService
    {
        Task<PaymentResponseDto> ProcessAsync(PaymentRequestDto request);
        Task<PaymentResponseDto?> GetByPnrAsync(string pnr);
        Task<PaymentResponseDto?> GetByBookingIdAsync(int bookingId);
        Task<List<PaymentResponseDto>> GetAllAsync();
    }
}
