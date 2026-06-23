using Employee.webapi.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using static Employee.webapi.Model.EmployeeModel;

namespace Employee.webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeMaster : ControllerBase
    {
        private readonly EmplyoeeDBContext _context;

        //creating constructor to inject the dependency of DBContext class
        public EmployeeMaster(EmplyoeeDBContext context)
        {
            _context = context;
        }

        [HttpGet("GetAllEmployees")]
        public IActionResult GetEmployees()
        {
            var employeesdetail = _context.Employees.ToList();
            return Ok(employeesdetail);

        }

        [HttpPost("AddEmployee")]

        public IActionResult AddEmployee([FromBody] EmployeeModel employeesdetail)
        {
            bool exist = _context.Employees.Any(e => e.name.ToLower() == employeesdetail.name.ToLower());
            if (exist)
            {
                return BadRequest("Employee name must be Unique");

            }
            _context.Employees.Add(employeesdetail);
            _context.SaveChanges();
            return Ok("Employee Added Successfully");
        }

        [HttpPut("UpdateEmployee")]
        public IActionResult UpdateEmployee([FromBody] EmployeeModel employees)
        {
            // varibale ekak hadagena eken check karanawa department ekak thiyenwda kiyla
            var existingEmployee = _context.Employees.Find(employees.employeeId);
            if (existingEmployee == null)
            {
                return NotFound("Employee not found");

            }
            bool existEmployeeName = _context.Employees.Any(d => d.name.ToLower() == employees.name.ToLower());
            if (existEmployeeName)
            {
                return BadRequest("Employee name must be Unique");
            }
            // if employee exist , update these two fields
            existingEmployee.name = employees.name;
            existingEmployee.name = employees.name;
            _context.SaveChanges();
            return Ok("Employee Updated Successfully");

        }


        [HttpDelete("DeleteEmployee/{id}")]
        public IActionResult DeleteEmployee (int id)
        {
            var employee = _context.Employees.Find(id);
            if (employee == null)
            {
                return NotFound("Employee not found");
            }

            _context.Employees.Remove(employee);
            _context.SaveChanges();
            return Ok("Employee deleted Successfully");

        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var user = await _context.Employees.FirstOrDefaultAsync(x => x.email == model.email 
                //&& x.contactNo == model.contactNo
                );

                if (user == null)
                    return Unauthorized(new { Message = "Invalid Email or password" });

                if (user.contactNo != model.contactNo)
                    return Unauthorized(new { Message = "Invalid Email or password" });

                return Ok(new
                {
                    message = "Login Successfull",
                    data = new
                    {
                        user.employeeId,
                        user.name,
                        user.address,
                        user.city,
                        user.designationId,
                        user.email,
                        user.contactNo ,
                        user.role
                    }

                });


            } catch (Exception ex) {

                return StatusCode (500 , new { Message =  ex.Message });
            }

        }
    }
}
