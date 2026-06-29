using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.CM
{
    [Keyless]
    public partial class BcmCmRequestVw
    {
        public long Id { get; set; }

        public string? Title { get; set; }

        public long? InitiatedBy { get; set; }

        public string? Initiated { get; set; }

        public long? DepartmentBy { get; set; }

        public string? Department { get; set; }

        public string? RequestDate { get; set; }

        public string? RequestDescription { get; set; }

        public string? Reason { get; set; }

        public string? Benefit { get; set; }

        public string? Purpose { get; set; }

        public string? Alternate { get; set; }

        public bool IsDeleted { get; set; }

        [Column("BCM_CM_ApprovalSateId")]
        public long? BcmCmApprovalSateId { get; set; }

        public string? ApprovalSate { get; set; }

        [Column("Color_Approval")]
        public string? ColorApproval { get; set; }

        [Column("BCM_CM_stages_RequestId")]
        public long? BcmCmStagesRequestId { get; set; }

        [Column("status")]
        public string? Status { get; set; }

        [Column("Color_Status")]
        public string? ColorStatus { get; set; }
    }
}
