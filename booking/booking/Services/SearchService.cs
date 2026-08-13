namespace booking.Services
{
    public class SearchService : ISearchService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<SearchService> _logger;

        public SearchService(HttpClient httpClient, ILogger<SearchService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<bool> FlightExistsAsync(int flightId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/Search/Flight/{flightId}");
                _logger.LogInformation("FlightExists check for {FlightId} — Status: {Status}", flightId, response.StatusCode);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling Search Service for FlightId {FlightId}", flightId);
                return false;
            }
        }

        public async Task<FareDto?> GetFareAsync(int flightId, string className)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/Fare/flight/{flightId}");
                if (!response.IsSuccessStatusCode) return null;

                var fares = await response.Content.ReadFromJsonAsync<List<FareDto>>();
                return fares?.FirstOrDefault(f => f.Class.Equals(className, StringComparison.OrdinalIgnoreCase));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching fare for FlightId {FlightId}, Class {Class}", flightId, className);
                return null;
            }
        }
    }
}
