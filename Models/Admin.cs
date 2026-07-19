using System.ComponentModel.DataAnnotations;

namespace WaterWastageManagement.Models
{
    public class Admin
    {
        [Key]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
