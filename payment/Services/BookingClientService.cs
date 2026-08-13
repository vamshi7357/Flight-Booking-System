namespace payment.Services
{
    public class PassengerDto
    {
        public int PassengerId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }

    public class BookingDto
    {
        public int BookingId { get; set; }
        public int FlightId { get; set; }
        public string BookingStatus { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public List<PassengerDto> Passengers { get; set; } = new();
        public int PassengerCount => Passengers?.Count ?? 0;
    }

    public interface IBookingClientService
    {
        Task<BookingDto?> GetBookingAsync(int bookingId);
    }

    public class BookingClientService : IBookingClientService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<BookingClientService> _logger;

        public BookingClientService(HttpClient httpClient, ILogger<BookingClientService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<BookingDto?> GetBookingAsync(int bookingId)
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
