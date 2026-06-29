using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.CM
{
    [Keyless]
    public partial class BcmCmChangeExecutionRecordVw
    {
        public long Id { get; set; }

        public string? ExecutedChanges { get; set; }

        public string? EffectiveDate { get; set; }

        public long? VerifiedBy { get; set; }

        public string? Verified { get; set; }

        [StringLength(10)]
        public string? VerificationDate { get; set; }

        public string? StageChangJustification { get; set; }

        public bool IsDeleted { get; set; }

        public long? ChgRequestId { get; set; }

        public long? RequestStagId { get; set; }

        [Column("status")]
        public string? Status { get; set; }

        public string? Color { get; set; }
    }
}
