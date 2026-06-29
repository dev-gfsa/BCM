using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Excersise
{
    [Table("BCM_ET_ ExercisesRecords")]
    public partial class BcmEtExercisesRecord
    {
        [Key]
        public long Id { get; set; }
        public string? Title { get; set; }
        public string? Time { get; set; }
        [Column("URL")]
        public string? Url { get; set; }
        public string? DisposalMode { get; set; }
        public long? AuthorityforDisposal { get; set; }
        public long? ExerciseId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
