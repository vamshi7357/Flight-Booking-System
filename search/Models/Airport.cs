using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace search.Models
{
    public class Airport
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int AirportId { get; set; }
        public required string AirportName { get; set; }
        public required string City { get; set; }
        public required string Country { get; set; }
    }
}