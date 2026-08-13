using check_in.DTOs;

namespace check_in.Services
{
     public interface IBookingClientService
    {
        Task<BookingDto?> GetBookingByIdAsync(int bookingId);
    }
}
