using System.ComponentModel.DataAnnotations;
using Employee.Api.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentMasterController : ControllerBase
    {
        private readonly EmployeeDbContext _context;
        public DepartmentMasterController(EmployeeDbContext context)
        {
            _context = context;
        }
        [HttpGet("GetAllDepartment")]
        public IActionResult GetAllDepartment()
        {
            var deptList = _context.Departments.ToList();
            if (deptList == null)
                return NotFound("No Employee is Present");
            else
                return Ok(deptList);
        }
        [HttpPost("Add")]
        public IActionResult Add(Department dept)
        {
            _context.Departments.Add(dept);
            _context.SaveChanges();
            return Ok();
        }
        [HttpPut("Update{id}")]
        public IActionResult Update(int id ,Department dept)
        {
            if (dept == null || id != dept.DepartmentId)
            {
                return BadRequest("Cannot be empty!");
            }
            var _department = _context.Departments.Find(id);
            if(_department == null)
            {
                return NotFound("Department Not Found");
            }
            _department.DepartmentName = dept.DepartmentName;
            _department.IsActive = dept.IsActive;
            _context.SaveChanges();
            return Ok("Succesfully Updated");

        }
        [HttpDelete("Delete")]
        public IActionResult Delete(int id)
        {
            var _department = _context.Departments.Find(id);
            if(_department == null)
            {
                return NotFound($"Department with {id} not Found");
            }
            _context.Departments.Remove(_department);
            _context.SaveChanges();
            return Ok("Deleted Successfully");
        }
    }
}
