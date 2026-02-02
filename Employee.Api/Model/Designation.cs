using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee.Api.Model
{
    [Table("DesignationTable")]
    public class Designation
    {
        public int DesignationId { get; set; }

        public string DepartmentId { get; set; } = "";
        [Required,MaxLength(50)]
        public string DesignationName { get; set; } = "";

    }
}
