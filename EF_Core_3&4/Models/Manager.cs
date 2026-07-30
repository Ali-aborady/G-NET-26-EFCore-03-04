using System.ComponentModel.DataAnnotations;

namespace EF_Core_3_4.Models
{
    public class Manager
    {
        public int ManagerId { get; set; }

        [Required]
        [MaxLength(120)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        public DateTime HireDate { get; set; }

        public Branch? Branch { get; set; }
    }
}
