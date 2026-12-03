using System.ComponentModel.DataAnnotations;

namespace EventBooking.Application.DTOs.Auth
{
    public class RegisterDto
    {
        [Required, MaxLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6)]
        public string Password { get; set; } = string.Empty;

        // if true, the user is organizer, otherwise, the user is attendee
        public bool IsOrganizer { get; set; } = false;
    }
}
