using booking.DTOs;
using booking.Models;
using booking.Repositories;
using Shared.Exceptions;

namespace booking.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepo;
        private readonly ISearchService _searchService;
        private readonly ILogger<BookingService> _logger;

        public BookingService(IBookingRepository bookingRepo, ISearchService searchService, ILogger<BookingService> logger)
        {
            _bookingRepo = bookingRepo;
            _searchService = searchService;
            _logger = logger;
        }

        public async Task<BookingResponseDto> CreateBookingAsync(CreateBookingDto dto, int userId)
        {
            _logger.LogInformation("Creating booking for UserId {UserId}, FlightId {FlightId}", userId, dto.FlightId);

            var flightExists = await _searchService.FlightExistsAsync(dto.FlightId);
            if (!flightExists)
                throw new NotFoundException($"Flight {dto.FlightId} not found.");

            var fare = await _searchService.GetFareAsync(dto.FlightId, dto.Class);
            if (fare == null)
                throw new BusinessException("Fare mismatch. Invalid booking details.");

            var isDuplicate = await _bookingRepo.IsDuplicateBookingAsync(userId, dto.FlightId, dto.Passengers);
            if (isDuplicate)
                throw new BusinessException("A booking with the same flight and passengers already exists.");

            var totalAmount = fare.Price * dto.Passengers.Count;

            var passengers = new List<Passenger>();
            foreach (var p in dto.Passengers)
            {
                var existing = await _bookingRepo.FindPassengerAsync(p.FirstName, p.LastName, p.Age, p.Gender);
                passengers.Add(existing ?? new Passenger
                {
                    FirstName = p.FirstName,
                    LastName = p.LastName,
                    Age = p.Age,
                    Gender = p.Gender
                });
            }

            var booking = new Booking
            {
                UserId = userId,
                FlightId = dto.FlightId,
                Class = dto.Class,
                TotalAmount = totalAmount,
                BookingStatus = "PENDING",
                CreatedDate = DateTime.UtcNow,
                Passengers = passengers
            };

            await _bookingRepo.CreateAsync(booking);
            _logger.LogInformation("Booking {BookingId} created — status PENDING, TotalAmount {TotalAmount}", booking.BookingId, totalAmount);

            return MapToResponse(booking);
        }

        public async Task<BookingResponseDto?> GetBookingAsync(int bookingId)
        {
            var booking = await _bookingRepo.GetByIdAsync(bookingId);
            return booking == null ? null : MapToResponse(booking);
        }

        public async Task<List<BookingResponseDto>> GetUserBookingsAsync(int userId)
        {
            var bookings = await _bookingRepo.GetByUserIdAsync(userId);
            return bookings.Select(MapToResponse).ToList();
        }

        public async Task<List<BookingResponseDto>> GetAllBookingsAsync()
        {
            var bookings = await _bookingRepo.GetAllAsync();
            return bookings.Select(MapToResponse).ToList();
        }

        private static BookingResponseDto MapToResponse(Booking booking) => new()
        {
            BookingId = booking.BookingId,
            UserId = booking.UserId,
            FlightId = booking.FlightId,
            Class = booking.Class,
            TotalAmount = booking.TotalAmount,
            BookingStatus = booking.BookingStatus,
            CreatedDate = booking.CreatedDate,
            Passengers = booking.Passengers.Select(p => new PassengerResponseDto
            {
                PassengerId = p.PassengerId,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Age = p.Age,
                Gender = p.Gender
            }).ToList()
        };
    }
}
