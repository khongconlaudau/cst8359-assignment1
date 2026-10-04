using System.ComponentModel.DataAnnotations;

namespace Assignment1.Models
{
    public class Attendee
    {
        [Required(ErrorMessage = "Name can not be emptied.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email can not be emptied.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = string.Empty;
    }
}
