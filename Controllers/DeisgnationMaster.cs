using Employee.webapi.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee.webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeisgnationMaster : ControllerBase
    {
        private readonly EmplyoeeDBContext _context;

        //creating constructor to inject the dependency of DBContext class
        public DeisgnationMaster(EmplyoeeDBContext context)
        {
            _context = context;
        }

        [HttpGet("GetAllDesignations")]
        public IActionResult GetDesignations()
        {
            var designations = _context.Designations.ToList();
            return Ok(designations);

        }

        [HttpPost("AddDesignation")]

        public IActionResult AddDesignation([FromBody] Designation designation)
        {
            bool exist = _context.Designations.Any(d => d.designationName.ToLower() == designation.designationName.ToLower());
            if (exist)
            {
                return BadRequest("Designation name must be Unique");

            }
            _context.Designations.Add(designation);
            _context.SaveChanges();
            return Ok("Designation Added Successfully");
        }

        [HttpPut("UpdateDesignation")]
        public IActionResult UpdateDesignation([FromBody] Designation designation)
        {
            // varibale ekak hadagena eken check karanawa department ekak thiyenwda kiyla
            var existingDesignation = _context.Designations.Find(designation.designationId);
            if (existingDesignation == null)
            {
                return NotFound("Designation not found");

            }
            bool existdesignationname = _context.Designations.Any(d => d.designationName.ToLower() == designation.designationName.ToLower());
            if (existdesignationname)
            {
                return BadRequest("Designation name must be Unique");
            }
            // if designation exist , update these two fields
            existingDesignation.designationName = designation.designationName;
            _context.SaveChanges();
            return Ok("Designation Updated Successfully");

        }


        [HttpDelete("DeleteDesignation/{id}")]
        public IActionResult DeleteDesignation(int id)
        {
            var designation = _context.Designations.Find(id);
            if (designation == null)
            {
                return NotFound("Designation not found");
            }

            _context.Designations.Remove(designation);
            _context.SaveChanges();
            return Ok("Designation deleted Successfully");

        }

    }
}
