using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Employee.Api.Model;
namespace Employee.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterController : ControllerBase
    {
        private readonly EmployeeDbContext _context;
        public RegisterController(EmployeeDbContext context)
        {
            _context = context;
        }
        [HttpPost("Register")]
        public IActionResult Register(Register regis)
        {
            if(regis.Email == "string" || regis.Password == "string" || regis.ConfirmPassword == "string")
            {
                return BadRequest("Invalid");
            }
            else 
            {
                _context.Registers.Add(regis);
                _context.SaveChanges();
                return Ok(regis);
            }
        }
    }
}
