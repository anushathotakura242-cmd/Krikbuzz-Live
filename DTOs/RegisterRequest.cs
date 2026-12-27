using System.ComponentModel.DataAnnotations;

namespace Krikbuzz.API.DTOs
{
    public class RegisterRequest
    {
        [Required]
        public string DisplayName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;
    }
}
