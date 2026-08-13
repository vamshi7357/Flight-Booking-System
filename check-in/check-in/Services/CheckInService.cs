using check_in.DTOs;
using check_in.Models;
using check_in.Repositories;
using check_in.Utilities;
using Shared.Exceptions;

namespace check_in.Services
{
    public class CheckInService : ICheckInService
    {
        private readonly ICheckInRepository _checkInRepo;
        private readonly IPaymentClientService _paymentClient;
        private readonly IBookingClientService _bookingClient;
        private readonly ILogger<CheckInService> _logger;

        public CheckInService(
            ICheckInRepository checkInRepo,
            IPaymentClientService paymentClient,
            IBookingClientService bookingClient,
            ILogger<CheckInService> logger)
        {
            _checkInRepo = checkInRepo;
            _paymentClient = paymentClient;
            _bookingClient = bookingClient;
            _logger = logger;
        }

        public async Task<CheckInResponseDto> CheckInAsync(CheckInRequestDto request)
        {
            _logger.LogInformation("Check-in requested for PNR {PNR}", request.PNR);

            var payment = await _paymentClient.GetByPnrAsync(request.PNR);
            if (payment == null)
                throw new NotFoundException($"No payment record found for PNR {request.PNR}.");

            if (payment.Status != "SUCCESS")
                throw new BusinessException("Booking is not confirmed. Cannot perform check-in.");

            var booking = await _bookingClient.GetBookingByIdAsync(payment.BookingId);
            if (booking == null)
                throw new NotFoundException($"No booking found for BookingId {payment.BookingId}.");

            if (booking.BookingStatus != "CONFIRMED")
                throw new BusinessException("Booking is not confirmed. Cannot perform check-in.");

            if (await _checkInRepo.AlreadyCheckedInAsync(booking.BookingId))
                throw new BusinessException("Passengers for this booking are already checked in.");

            var seats = SeatAssigner.AssignSeats(booking.Passengers.Count);

            var checkIns = booking.Passengers.Select((p, i) => new CheckIn
            {
                BookingId = booking.BookingId,
                PassengerId = p.PassengerId,
                SeatNumber = seats[i],
                Status = "CHECKED_IN",
                CheckInDate = DateTime.UtcNow
            }).ToList();

            await _checkInRepo.CreateBulkAsync(checkIns);
            _logger.LogInformation("Check-in completed for BookingId {BookingId}", booking.BookingId);

            return new CheckInResponseDto
            {
                PNR = request.PNR,
                BookingId = booking.BookingId,
                Message = "Check-in Successful",
                Seats = booking.Passengers.Select((p, i) => new PassengerSeatDto
                {
                    PassengerName = $"{p.FirstName} {p.LastName}",
                    SeatNumber = seats[i]
                }).ToList()
            };
        }
    }
}
