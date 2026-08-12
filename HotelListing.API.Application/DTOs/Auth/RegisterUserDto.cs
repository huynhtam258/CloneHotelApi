using System.ComponentModel.DataAnnotations;

namespace HotelListing.API.Application.DTOs.Auth
{
    public class RegisterUserDto: IValidatableObject
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, MinLength(6)]
        public string Password { get; set; }

        [Required, MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        public string Role { get; set; }

        public int? AssociatedHotelId { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Role == "Hotel Admin" && AssociatedHotelId.GetValueOrDefault() < 1) {
                yield return new ValidationResult(
                    "Please provide a valid Hotel Id",
                    [nameof(AssociatedHotelId)]);
            }
        }
    }
}
