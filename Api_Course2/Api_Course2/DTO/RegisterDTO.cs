using System.ComponentModel.DataAnnotations;

namespace Api_Course2.DTO
{
    public class RegisterDTO
    {
        [Required]
        public string UserName { get; set; }
        [Required]

        public string Password { get; set; }
        [Required]

        public string Email { get; set; }

        public string? PhoneNumber { get; set; }
    }
}
