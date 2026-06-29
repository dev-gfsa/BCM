using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Excersise

{
    [Table("BCM_ET_ExercisesReport")]
    public partial class BcmEtExercisesReport
    {
        [Key]
        public long Id { get; set; }
        public string? Name { get; set; }
        public long? BcmEtTestTypeId { get; set; }
        public string? Result { get; set; }
        public string? NeedsMoreExercise { get; set; }
        public string? LessonedLearned { get; set; }
        public string? AdditionalResourcesRequired { get; set; }
        public long? ExerciseId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
