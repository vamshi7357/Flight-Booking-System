using booking.DTOs;

namespace booking.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(HttpClient httpClient, ILogger<PaymentService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<PaymentResponseDto> ProcessPaymentAsync(int bookingId, decimal amount)
        {
            try
            {
                _logger.LogInformation("Calling Payment Service for BookingId {BookingId}, Amount {Amount}", bookingId, amount);

                var request = new PaymentRequestDto { BookingId = bookingId, Amount = amount };
                var response = await _httpClient.PostAsJsonAsync("/api/payment/process", request);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Payment Service returned {StatusCode} for BookingId {BookingId}", response.StatusCode, bookingId);
                    return new PaymentResponseDto { Status = "FAILED", Message = "Payment Service error." };
                }

                var result = await response.Content.ReadFromJsonAsync<PaymentResponseDto>();
                return result ?? new PaymentResponseDto { Status = "FAILED", Message = "Empty response from Payment Service." };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Payment Service call failed for BookingId {BookingId}", bookingId);
                return new PaymentResponseDto { Status = "FAILED", Message = ex.Message };
            }
        }
    }
}
