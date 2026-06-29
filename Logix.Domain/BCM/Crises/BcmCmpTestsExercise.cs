using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_TestsExercises")]
    public partial class BcmCmpTestsExercise
    {
        [Key]
        public long Id { get; set; }
        [Column("BCM_ET_ExerciseId")]
        public long? BcmEtExerciseId { get; set; }
        public long? BcmCmpPlanId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
