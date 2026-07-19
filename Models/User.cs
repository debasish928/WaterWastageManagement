using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WaterWastageManagement.Models
{
    public class User
    {
       
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Range(0, 50)]
        [Display(Name = "Family Members")]
        public int? FamilyMembersCount { get; set; }

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [Key]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string City { get; set; } = string.Empty;

        [Required]
        public string State { get; set; } = string.Empty;

        [Required]
        public string Pincode { get; set; } = string.Empty;

        [Required]
        [MaxLength(1)]
        public string Gender { get; set; } = string.Empty;
        public string ProfilePicName { get; set; }
        [NotMapped]
        public IFormFile ProfilePicFile { get; set; }
        public string SecurityQuestion { get; set; }
        public string Answer { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [NotMapped]
        public string OtpCode { get; set; } = string.Empty;

        [Required]
        [Compare("Password")]
        [DataType(DataType.Password)]
        [NotMapped]
        public string ConfirmPassword { get; set; } = string.Empty;
        public bool IsActive { get; set; } = false;
    }

}
