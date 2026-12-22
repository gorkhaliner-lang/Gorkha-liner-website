
using System.ComponentModel.DataAnnotations;

namespace Gorkhaliner.API.Models
{
    public class Enquiry
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = "";

        [Required]
        [MaxLength(20)]
        public string Phone { get; set; } = "";

        [MaxLength(150)]
        public string? Email { get; set; }

        [MaxLength(100)]
        public string? Requirement { get; set; }

        [MaxLength(2000)]
        public string? Message { get; set; }

        public DateTime CreatedAt { get; set; }
            = DateTime.UtcNow;
    }
}
