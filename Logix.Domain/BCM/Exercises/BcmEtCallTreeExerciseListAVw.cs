using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmEtCallTreeExerciseListAVw
    {
        public long Id { get; set; }
        public long? BcmEmpId { get; set; }
        public string? PersonContacted { get; set; }
        [Column("EmployeeID")]
        public long? EmployeeId { get; set; }
        public string? TimeOfContact { get; set; }
        [Column("Contact_method")]
        public string? ContactMethod { get; set; }
        [Column("Contact_Number")]
        public string? ContactNumber { get; set; }
        [Column("Cause_of_failure")]
        public string? CauseOfFailure { get; set; }
        public long? CallTreeExerciseMethodId { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
