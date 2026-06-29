using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Exercises
{
    [Table("BCM_ET_CallTree_ExerciseList_Bs")]
    public partial class BcmEtCallTreeExerciseListB
    {
        [Key]
        public long Id { get; set; }
        public long? BcmEmpId { get; set; }
        [StringLength(8)]
        public string? StartTime { get; set; }
        [StringLength(8)]
        public string? EndTime { get; set; }
        public string? ElapseTime { get; set; }
        public long? CallTreeExerciseMethodId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        [Column("startdate")]
        [StringLength(10)]
        public string? Startdate { get; set; }
        [Column("enddate")]
        [StringLength(10)]
        public string? Enddate { get; set; }
    }
}
