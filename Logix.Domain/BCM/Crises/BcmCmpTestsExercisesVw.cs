using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpTestsExercisesVw
    {
        public long? Id { get; set; }
        [Column("BCM_ET_ExerciseId")]
        public long? BcmEtExerciseId { get; set; }
        [Column("Plan_name")]
        [StringLength(250)]
        public string PlanName { get; set; } = null!;
        [Column("Description_Plan")]
        public string? DescriptionPlan { get; set; }
        public long? BcmCmpPlanId { get; set; }
        [Column("Exercise_Name")]
        public string? ExerciseName { get; set; }
        public string? Objectives { get; set; }
        public string? Date { get; set; }
        public string? Duration { get; set; }
        [Column("Exercise_Tests_Id")]
        public long ExerciseTestsId { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
