using System.ComponentModel.DataAnnotations;

namespace Assignment1.Models
{
    public class Attendee
    {
        [Key]
        [MaxLength(64)]
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Name can not be emptied.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email can not be emptied.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; } = string.Empty;

        public int EventId { get; set; }
        
        public Event? Event { get; set; }
    }
}
