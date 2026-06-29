using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmEtExercisesRecordVw
    {
        public long Id { get; set; }
        public string? Title { get; set; }
        public string? Time { get; set; }
        [Column("URL")]
        public string? Url { get; set; }
        public string? DisposalMode { get; set; }
        public long? AuthorityforDisposal { get; set; }
        [Column("AuthorityforDisposal_Name")]
        public string? AuthorityforDisposalName { get; set; }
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
