using check_in.DTOs;

namespace check_in.Services
{
    public interface ICheckInService
    {
        Task<CheckInResponseDto> CheckInAsync(CheckInRequestDto request);
    }
}
