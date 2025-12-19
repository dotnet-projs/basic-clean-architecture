using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LeaveManagementSystem.Data
{
    public class LeaveType
    {
        public int Id { get; set; }
        // [Column(TypeName = "nvarchar(150)")] or
        [MaxLength(150)]
        public string Name { get; set; }
        public int NumerOfDays { get; set; }
    }
}
