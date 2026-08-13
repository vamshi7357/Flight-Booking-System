using search.DTOs;
using search.Models;

namespace search.Services
{
    public interface IAirportService
    {
        Task<IEnumerable<Airport>> GetAllAirportsAsync();
        Task<Airport?> GetAirportByIdAsync(int id);
        Task<Airport> CreateAirportAsync(AirportDto dto);
        Task<Airport> UpdateAirportAsync(int id, AirportDto dto);
        Task DeleteAirportAsync(int id);
    }
}
