using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Excersise
{
    [Keyless]
    public partial class BcmEtRelatedBcpVw
    {
        public long Id { get; set; }
        [Column("ET_ExerciseId")]
        public long? EtExerciseId { get; set; }
        [Column("Exercise_Name")]
        public string? ExerciseName { get; set; }
        [Column("BCPIdd")]
        public long? Bcpidd { get; set; }
        public string? Name { get; set; }
        public string? Overview { get; set; }
        public string? Scope { get; set; }
        public string? Policy { get; set; }
        public string? Objective { get; set; }
        public string? ApprovalDate { get; set; }
        public string? Department { get; set; }
        public string? Employee { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
