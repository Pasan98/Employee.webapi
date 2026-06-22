using Employee.webapi.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee.webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentMaster : ControllerBase
    {
        private readonly EmplyoeeDBContext _context;

        //creating constructor to inject the dependency of DBContext class
        public DepartmentMaster(EmplyoeeDBContext context)
        {
            _context = context;
        }

        [HttpGet("GetAllDepartments")]
        public IActionResult GetDepartments()
        {
            var departments = _context.Departments.ToList();
            return Ok(departments);

        }

        [HttpPost("AddDepartment")]

        public IActionResult AddDepartment([FromBody] Department dept)
        {
            bool exist = _context.Departments.Any(d => d.departmentName.ToLower() == dept.departmentName.ToLower());
            if (exist)
            {
                return BadRequest("Department name must be Unique");

            }
            _context.Departments.Add(dept);
            _context.SaveChanges();
            return Ok("Department Added Successfully");
        }

        [HttpPut("UpdateDepartment")]
        public IActionResult UpdateDepartment([FromBody] Department dept)
        {
            // varibale ekak hadagena eken check karanawa department ekak thiyenwda kiyla
            var existingDept = _context.Departments.Find(dept.departmentId);
            if (existingDept == null)
            {
                return NotFound("Department not found");
                 
            }
            bool existdepartmentname = _context.Departments.Any(d => d.departmentName.ToLower() == dept.departmentName.ToLower());
            if (existdepartmentname) 
            {
                return BadRequest("Department name must be Unique");
            }
            // if department exist , update these two fields
            existingDept.departmentName = dept.departmentName;
            existingDept.isActive = dept.isActive;
            _context.SaveChanges();
            return Ok("Department Updated Successfully");

        }


        [HttpDelete ("DeleteDepartment/{id}")]
         public IActionResult DeleteDepartment(int id)
        {
            var dept = _context.Departments.Find(id);
            if (dept == null)
            {
                return NotFound("Department not found");
            }

            _context.Departments.Remove(dept);
            _context.SaveChanges();
            return Ok("Department deleted Successfully");

        }
    } 
}
