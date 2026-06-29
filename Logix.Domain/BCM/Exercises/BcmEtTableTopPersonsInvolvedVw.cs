using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmEtTableTopPersonsInvolvedVw
    {
        public long Id { get; set; }
        public long? BcmPersonId { get; set; }
        [Column("Emp_Name")]
        public string? EmpName { get; set; }
        public long? Designation { get; set; }
        [Column("Position_Name")]
        public string? PositionName { get; set; }
        public long? TopTestMethodId { get; set; }
        public string? FunctionTested { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
