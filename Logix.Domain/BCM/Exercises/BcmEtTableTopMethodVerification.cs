using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Exercises
{
    [Table("BCM_ET_TableTopMethodVerification")]
    public partial class BcmEtTableTopMethodVerification
    {
        [Key]
        public long Id { get; set; }
        public string? ProposedAction { get; set; }
        public long? Responsibility { get; set; }
        public string? ClosureDate { get; set; }
        public long? ExercisesState { get; set; }
        public long? TopTestMethodId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
