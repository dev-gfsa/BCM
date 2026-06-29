using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.CM
{
    [Table("BCM_CM_ChangeExecutionRecords")]
    public partial class BcmCmChangeExecutionRecord
    {
        [Key]
        public long Id { get; set; }
        public string? ExecutedChanges { get; set; }
        public string? EffectiveDate { get; set; }
        public long? VerifiedBy { get; set; }
        [StringLength(10)]
        public string? VerificationDate { get; set; }
        public long? RequestStagId { get; set; }
        public string? StageChangJustification { get; set; }
        public long? ChgRequestId { get; set; }
        public long CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }
    }
}
