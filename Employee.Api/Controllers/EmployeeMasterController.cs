using System.Runtime.CompilerServices;
using Employee.Api.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeMasterController : ControllerBase
    {
        private readonly EmployeeDbContext _context;
        public EmployeeMasterController(EmployeeDbContext context)
        {
            _context = context;
        }
        [HttpGet("Get")]
        public IActionResult Get()
        {
            var users = _context.Employees.ToList();
            if(users.Count == 0)
            {
                return NotFound("Empty! No employee Present");
            }
            return Ok(users);
        }
        [HttpGet()]
        public IActionResult GetById(int id)
        {
            var employee = _context.Employees.Find(id);
            if(employee == null)
            {
                return NotFound("Not Found");
            }
            return Ok(employee);
        }
        [HttpPost("Add Data")]
        public IActionResult Add(Employee1 emp)
        {
            _context.Employees.Add(emp);
            emp.CreatedDate = DateTime.Now;
            emp.ModifiedDate = DateTime.Now;
            _context.SaveChanges();
            return Ok("Successfully Added");
        }
        [HttpPut("Update")]
        public IActionResult Update(int id , Employee1 emp)
        {
            var employee = _context.Employees.Find(id);
            if(employee == null)
            {
                return NotFound("Employee Not Found");
            }
            emp.Name = employee.Name;
            emp.ContactNo = employee.ContactNo;
            emp.Email = employee.Email;
            emp.Pincode = employee.Pincode;
            emp.City = employee.City;
            emp.State = employee.State;
            _context.SaveChanges();
            return Ok("Updated Successfully");
        }
        [HttpDelete("Delete")]
        public IActionResult Delete(int id)
        {
            var employee = _context.Employees.Find(id);
            if(employee == null)
            {
                return NotFound("Not Found");
            }
            _context.Employees.Remove(employee);
            return Ok("Deleted Successfully");
        }
        [HttpPost("Login")]
        public IActionResult Login([FromBody] logindto login)
        {
            var user = _context.Employees.FirstOrDefault(x => x.Email == login.Email && x.ContactNo == login.ContactNo);
            if (user == null)
            {
                return NotFound("Invalid Email or Password");
                ;
            }
            if (user.Email != login.Email)
            {
                return NotFound("Invalid Email or Password");
            }
            return Ok(new
            {
                message = "Success",
                data = new
                {
                    user.Name,
                    user.Email,
                    user.ContactNo,
                    user.Pincode,
                    user.State,
                    user.City,
                    user.DesignationId,
                }
            });
        }
    }
}
