namespace check_in.DTOs
{
    public class CheckInRequestDto
    {
        public required string PNR { get; set; }
    }

    public class PassengerSeatDto
    {
        public string PassengerName { get; set; } = string.Empty;
        public string SeatNumber { get; set; } = string.Empty;
    }

    public class CheckInResponseDto
    {
        public string PNR { get; set; } = string.Empty;
        public int BookingId { get; set; }
        public List<PassengerSeatDto> Seats { get; set; } = new();
        public string Message { get; set; } = string.Empty;
    }

    // From Payment Service — PNR lookup
    public class PaymentDto
    {
        public int BookingId { get; set; }
        public string PNR { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string TransactionId { get; set; } = string.Empty;
    }

    // From Booking Service — booking details by BookingId
    public class BookingDto
    {
        public int BookingId { get; set; }
        public string BookingStatus { get; set; } = string.Empty;
        public List<PassengerDto> Passengers { get; set; } = new();
    }

    public class PassengerDto
    {
        public int PassengerId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }
}
