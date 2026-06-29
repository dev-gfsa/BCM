using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmEtExercisesTestCalenderVw
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public long TestCalenderType { get; set; }
        public string? TestType { get; set; }
        public long? Frquency { get; set; }
        [Column("Test_Frequency")]
        public string? TestFrequency { get; set; }
        public long? ExerciseId { get; set; }
        public string? Exercises { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        [Column("PLanName")]
        public string? PlanName { get; set; }
        public string? PlanToTestid { get; set; }

    }
}
