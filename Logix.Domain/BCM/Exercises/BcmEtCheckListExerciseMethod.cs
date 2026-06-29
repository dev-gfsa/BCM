using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Exercises
{
    [Table("BCM_ET_CheckListExerciseMethod")]
    public partial class BcmEtCheckListExerciseMethod
    {
        [Key]
        public long Id { get; set; }
        public string? Details { get; set; }
        public string? Date { get; set; }
        public long? BcmLocationId { get; set; }
        public long? BcmProcesseId { get; set; }
        public long? ExerciseId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
