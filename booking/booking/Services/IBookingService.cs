using booking.DTOs;

namespace booking.Services
{
    public interface IBookingService
    {
        Task<BookingResponseDto> CreateBookingAsync(CreateBookingDto dto, int userId);
        Task<BookingResponseDto?> GetBookingAsync(int bookingId);
        Task<List<BookingResponseDto>> GetUserBookingsAsync(int userId);
        Task<List<BookingResponseDto>> GetAllBookingsAsync();
    }
}
