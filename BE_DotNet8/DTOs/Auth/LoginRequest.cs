using System.ComponentModel.DataAnnotations;

namespace BE_DotNet8.DTOs.Auth
{
    public class LoginRequest
    {
        [Required, EmailAddress, StringLength(150)]
        public string Email { get; init; } = string.Empty;

        [Required, StringLength(100, MinimumLength = 6)]
        public string Password { get; init; } = string.Empty;
    }
}
