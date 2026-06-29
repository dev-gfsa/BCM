using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Exercises
{
    [Table("BCM_ET_Exercises")]
    public partial class BcmEtExercise
    {
        [Key]
        public long Id { get; set; }
        public string? Name { get; set; }
        public long? TestTypeId { get; set; }
        [Column("description")]
        public string? Description { get; set; }
        public string? Objectives { get; set; }
        public string? Date { get; set; }
        public string? Duration { get; set; }
        public long? BcmLocationId { get; set; }
        public long? Facilitator { get; set; }
        [Column("Days_Exercise_Start")]
        public string? DaysExerciseStart { get; set; }
        public string? Rate { get; set; }
        public long? ExercisesStateId { get; set; }
        [Column("RTO")]
        public string? Rto { get; set; }
        [Column("RPO")]
        public string? Rpo { get; set; }
        public long CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
