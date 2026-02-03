using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee.Api.Model
{
    [Table("Register")]
    public class Register
    {
        [Required,MaxLength(20)]
        [Key]
        public string? Email { get; set; }
        [Required, MaxLength(20)]
        public string? Password { get; set; }
        [Required, MaxLength(20)]
        public string? ConfirmPassword { get; set; }

    }
}
