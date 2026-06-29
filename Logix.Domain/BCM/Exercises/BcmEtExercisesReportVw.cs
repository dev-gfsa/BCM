using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmEtExercisesReportVw
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public long? BcmEtTestTypeId { get; set; }
        [Column("BCM_ET_TestType_Name")]
        public string? BcmEtTestTypeName { get; set; }
        public string? Result { get; set; }
        public string? NeedsMoreExercise { get; set; }
        public string? LessonedLearned { get; set; }
        public string? AdditionalResourcesRequired { get; set; }
        public long? ExerciseId { get; set; }
        [Column("Exercise_Name")]
        public string? ExerciseName { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
