namespace booking.Services
{
    public class FareDto
    {
        public int FareId { get; set; }
        public string Class { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int FlightId { get; set; }
    }

    public interface ISearchService
    {
        Task<bool> FlightExistsAsync(int flightId);
        Task<FareDto?> GetFareAsync(int flightId, string className);
    }
}
