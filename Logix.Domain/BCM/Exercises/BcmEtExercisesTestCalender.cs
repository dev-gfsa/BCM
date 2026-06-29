using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Excersise
{
    [Table("BCM_ET_ExercisesTestCalender")]
    public partial class BcmEtExercisesTestCalender
    {
        [Key]
        public long Id { get; set; }
        public string? Name { get; set; }
        public long TestCalenderType { get; set; }
        public string? PlanToTestid { get; set; }
        public long? Frquency { get; set; }
        public long? ExerciseId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
