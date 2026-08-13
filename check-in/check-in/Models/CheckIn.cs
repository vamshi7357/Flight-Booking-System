using System.ComponentModel.DataAnnotations;

namespace check_in.Models
{
    public class CheckIn
    {
        [Key]
        public int CheckInId { get; set; }
        public int BookingId { get; set; }
        public int PassengerId { get; set; }
        public required string SeatNumber { get; set; }
        public string Status { get; set; } = "CHECKED_IN";
        public DateTime CheckInDate { get; set; } = DateTime.UtcNow;
    }
}
