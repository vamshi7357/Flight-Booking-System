using System.ComponentModel.DataAnnotations;

namespace booking.DTOs
{
    public class PassengerRequestDto 
    {
        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "First name must be between 2 and 50 characters.")]
        public required string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Last name must be between 2 and 50 characters.")]
        public required string LastName { get; set; }

        [Range(1, 120, ErrorMessage = "Age must be between 1 and 120.")]
        public int Age { get; set; }

        [RegularExpression("^(Male|Female|Other)$",ErrorMessage = "Gender must be Male,Female,other")]
        public required string Gender { get; set; }

       /* public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validGenders = new[] { "Male", "Female", "Other" };
            if (!validGenders.Contains(Gender, StringComparer.OrdinalIgnoreCase))
                yield return new ValidationResult(
                    "Invalid gender. Allowed values: Male, Female, Other.",
                    new[] { nameof(Gender) });
        }*/
    }


    public class PassengerResponseDto
    {
        public int PassengerId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
    }

    public class CreateBookingDto : IValidatableObject
    {
        [Range(1, int.MaxValue, ErrorMessage = "FlightId must be a positive integer.")]
        public int FlightId { get; set; }

        [Required(ErrorMessage = "Class is required.")]
        public string Class { get; set; } = string.Empty;

        [MinLength(1, ErrorMessage = "At least one passenger is required.")]
        public List<PassengerRequestDto> Passengers { get; set; } = new();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validClasses = new[] { "Economy", "Premium Economy", "Business" };
            if (!validClasses.Contains(Class, StringComparer.OrdinalIgnoreCase))
                yield return new ValidationResult(
                    "Invalid class. Allowed values: Economy, Premium Economy, Business.",
                    new[] { nameof(Class) });

            if (Passengers == null || Passengers.Count == 0)
                yield return new ValidationResult(
                    "At least one passenger is required.",
                    new[] { nameof(Passengers) });
        }
    }

public class BookingResponseDto
    {
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public int FlightId { get; set; }
        public string Class { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string BookingStatus { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public List<PassengerResponseDto> Passengers { get; set; } = new();
    }

    public class PaymentRequestDto
    {
        public int BookingId { get; set; }
        public decimal Amount { get; set; }
    }

    public class PaymentResponseDto
    {
        public string Status { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}

