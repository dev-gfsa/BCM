using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Exercises
{
    [Table("BCM_ET_CallTreeExerciseMethods")]
    public partial class BcmEtCallTreeExerciseMethod
    {
        [Key]
        public long Id { get; set; }
        public long? FunctionTest { get; set; }
        public string? Date { get; set; }
        [Column("Bcm_LocationId")]
        public long? BcmLocationId { get; set; }
        [Column("Bcm_EmpId")]
        public long? BcmEmpId { get; set; }
        public string TotalElapsedTime { get; set; } = null!;
        public string? SuccessRate { get; set; }
        public long? ExerciseId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
