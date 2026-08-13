using Microsoft.Data.SqlClient;

namespace payment.Services
{
    public interface ISearchClientService
    {
        Task DecrementSeatsAsync(int flightId, int count);
    }

    public class SearchClientService : ISearchClientService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<SearchClientService> _logger;

        public SearchClientService(IConfiguration config, ILogger<SearchClientService> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task DecrementSeatsAsync(int flightId, int count)
        {
            try
            {
                var connStr = _config.GetConnectionString("SearchConnectionString")!;
                await using var conn = new SqlConnection(connStr);
                await conn.OpenAsync();
                await using var cmd = new SqlCommand(
                    "UPDATE Flights SET AvailableSeats = AvailableSeats - @count WHERE FlightId = @id AND AvailableSeats >= @count", conn);
                cmd.Parameters.AddWithValue("@count", count);
                cmd.Parameters.AddWithValue("@id", flightId);
                var rows = await cmd.ExecuteNonQueryAsync();
                if (rows == 0)
                    _logger.LogWarning("Failed to decrement seats for FlightId {FlightId} — insufficient seats or not found.", flightId);
                else
                    _logger.LogInformation("Decremented {Count} seat(s) for FlightId {FlightId}", count, flightId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error decrementing seats for FlightId {FlightId}", flightId);
            }
        }
    }
}
