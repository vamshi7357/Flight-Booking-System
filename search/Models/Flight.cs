using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace search.Models
{
    public class Flight
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int FlightId { get; set; }
        public required string AirLine { get; set; }
        public required string Source { get; set; }
        public required string Destination { get; set; }
        public DateTime DateOfJourney { get; set; }
        public int TotalSeats { get; set; }
        public int AvailableSeats { get; set; }

        public int AirportId { get; set; }
        [ForeignKey("AirportId")]
        public Airport? Airport { get; set; }

        public ICollection<Fare> Fares { get; set; } = new List<Fare>();
    }
}