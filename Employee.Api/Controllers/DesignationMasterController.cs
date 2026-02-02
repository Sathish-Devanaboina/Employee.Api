using System.ComponentModel;
using Employee.Api.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DesignationMasterController : ControllerBase
    {
        private readonly EmployeeDbContext _context;
        public DesignationMasterController(EmployeeDbContext context)
        {
            _context = context;
        }
        [HttpGet("GetData")]
        public IActionResult Get()
        {
            var _designation = _context.Designations.ToList();
            if (_designation.Count == 0)
            {
                return NotFound("Empty");
            }
            return Ok(_designation);
        }
        [HttpPost("Add")]
        public IActionResult Add(Designation desig)
        {
            _context.Add(desig);
            _context.SaveChanges();
            return Ok("Added Successfully");
        }
        [HttpPut("Update")]
        public IActionResult Update(int id,[FromBody] Designation desig)
        {
            if(desig == null)
            {
                return BadRequest("Cannot Found");
            }
            var _desig = _context.Designations.Find(id);
            if(_desig == null)
            {
                return NotFound("DesignationId Not Found");
            }
            _desig.DepartmentId = desig.DepartmentId;
            _desig.DesignationName = desig.DesignationName;
            _context.SaveChanges();
            return Ok("Updated");
        }
        [HttpDelete("Delete")]
        public IActionResult Delete(int id)
        {
            var _desig = _context.Designations.Find(id);
            if( _desig == null)
            {
                return NotFound("Not Found");
            }
            _context.Designations.Remove(_desig);
            _context.SaveChanges();
            return Ok("Successfully Deleted");
        }
    }
}
