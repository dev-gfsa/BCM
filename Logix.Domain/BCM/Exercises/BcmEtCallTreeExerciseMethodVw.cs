using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmEtCallTreeExerciseMethodVw
    {
        public long Id { get; set; }
        public long? FunctionTest { get; set; }
        [Column("Function_Tested")]
        public string? FunctionTested { get; set; }
        public string? Date { get; set; }
        [Column("Bcm_LocationId")]
        public long? BcmLocationId { get; set; }
        public string? Location { get; set; }
        public string? Person { get; set; }
        [Column("Bcm_EmpId")]
        public long? BcmEmpId { get; set; }
        public string TotalElapsedTime { get; set; } = null!;
        public string? SuccessRate { get; set; }
        public string? Exercise { get; set; }
        public long? ExerciseId { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
