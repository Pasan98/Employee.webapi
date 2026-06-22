using Microsoft.EntityFrameworkCore;

namespace Employee.webapi.Model
{
    public class EmplyoeeDBContext:DbContext

    {
        public EmplyoeeDBContext(DbContextOptions<EmplyoeeDBContext> options):base(options)
        {

        }
        //connectiong relevant class to with database table
        public DbSet<EmployeeModel> Employees{ get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Designation> Designations { get; set; }


    }
}
