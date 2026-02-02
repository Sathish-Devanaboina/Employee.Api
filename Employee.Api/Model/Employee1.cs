using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace Employee.Api.Model
{
    [Table("EmployeeTable")]
    public class Employee1
    {
        [Key]
        public int EmployeeId { get; set; }
        [Required,MaxLength(50)]
        public string Name { get; set; } = "";
        [Required, MaxLength(10)]
        public string ContactNo { get; set; } = "";
        public string Email { get; set; } = "";
        public string City { get; set; } = "";
        public string State { get; set; } = "";
        [Required,MaxLength(6)]
        public string Pincode { get; set; } = "";
        public int DesignationId { get; set; }
        public DateTime CreatedDate {get; set;}
        public DateTime ModifiedDate {get; set;}
        

    }
    public class logindto
    {
        public string Email { get; set; } = "";
        public string ContactNo { get; set; } = "";

    }
}
