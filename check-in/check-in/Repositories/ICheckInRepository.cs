using check_in.Models;

namespace check_in.Repositories
{
    public interface ICheckInRepository
    {
        Task<List<CheckIn>> CreateBulkAsync(List<CheckIn> checkIns);
        Task<bool> AlreadyCheckedInAsync(int bookingId);
        Task<List<CheckIn>> GetAllAsync();
        Task<List<CheckIn>> GetByBookingIdAsync(int bookingId);
    }
}
