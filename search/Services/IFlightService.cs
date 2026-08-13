using search.DTOs;
using search.Models;

namespace search.Services
{
    public interface IFlightService
    {
        Task<IEnumerable<Flight>> GetAllFlightsAsync();
        Task<Flight?> GetFlightByIdAsync(int id);
        Task<IEnumerable<Flight>> SearchFlightsAsync(string source, string destination, DateTime date);
        Task<Flight> CreateFlightAsync(FlightDto dto);
        Task<Flight> UpdateFlightAsync(int id, FlightDto dto);
        Task DeleteFlightAsync(int id);
    }
}
