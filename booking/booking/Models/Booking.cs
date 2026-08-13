using System.ComponentModel.DataAnnotations;

namespace booking.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public int FlightId { get; set; }
        public string Class { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string BookingStatus { get; set; } = "PENDING";
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public List<Passenger> Passengers { get; set; } = new();
    }
}
