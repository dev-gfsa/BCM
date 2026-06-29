using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Exercises
{

    [Table("BCM_ET_Call_Tree_Exercise_List_A")]
    public partial class BcmEtCallTreeExerciseListum
    {
        [Key]
        public long Id { get; set; }
        public long? BcmEmpId { get; set; }

        public string? TimeOfContact { get; set; }
        [Column("Contact_method")]
        public string? ContactMethod { get; set; }
        [Column("Contact_Number")]
        public string? ContactNumber { get; set; }
        [Column("Cause_of_failure")]
        public string? CauseOfFailure { get; set; }
        public long? CallTreeExerciseMethodId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
