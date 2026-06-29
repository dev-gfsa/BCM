using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmEtTableTopMethodVerificationVw
    {
        public long Id { get; set; }
        public string? ProposedAction { get; set; }
        public long? Responsibility { get; set; }
        [Column("Responsible_Name")]
        public string? ResponsibleName { get; set; }
        public string? ClosureDate { get; set; }
        public long? ExercisesState { get; set; }
        [Column("Exercises_State")]
        public string? ExercisesState1 { get; set; }
        public long? TopTestMethodId { get; set; }
        [Column("TopTestMethod_Name")]
        public string? TopTestMethodName { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
