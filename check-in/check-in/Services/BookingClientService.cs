using check_in.DTOs;

namespace check_in.Services
{
    public class BookingClientService : IBookingClientService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<BookingClientService> _logger;

        public BookingClientService(HttpClient httpClient, ILogger<BookingClientService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<BookingDto?> GetBookingByIdAsync(int bookingId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/booking/{bookingId}");
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Booking Service returned {StatusCode} for BookingId {BookingId}", response.StatusCode, bookingId);
                    return null;
                }
                return await response.Content.ReadFromJsonAsync<BookingDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Booking Service for BookingId {BookingId}", bookingId);
                return null;
            }
        }
    }
}
