using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee.webapi.Model
{
    [Table("designationTbl")]
    public class Designation
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int designationId { get; set; }
       
        public int departmentid { get; set; }
        [Required, MaxLength(50)]
        public string designationName { get; set; } = string.Empty;

    }
}
