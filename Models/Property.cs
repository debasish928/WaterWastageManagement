using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WaterWastageManagement.Models
{
    public class Property
    {
        [Key]
        public int? PropertyId { get; set; }

        // Change this from int UserId to string UserEmail
        [Required]
        public string Email { get; set; } = string.Empty;

        // Ensure the ForeignKey points to the string property
        [ForeignKey("Email")]
        public User? User { get; set; }


        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string Zone { get; set; } = string.Empty;

        [Required]
        public string PropertyType { get; set; } = string.Empty;
    }
}