using System.ComponentModel.DataAnnotations;

namespace RoyalVilla_API.Model.DTO
{
    public class RegisterUserDTO
    {
        [Required]
        public string UserName { get; set; } = default!;
        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;
        [Required]
        public string Password { get; set; } = default!;
    }
}
