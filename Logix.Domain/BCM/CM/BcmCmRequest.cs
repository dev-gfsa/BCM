using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.CM
{
    [Table("BCM_CM_Requests")]
    public partial class BcmCmRequest
    {
        [Key]
        public long Id { get; set; }
        public long? InitiatedBy { get; set; }
        public long? DepartmentBy { get; set; }
        public string? RequestDate { get; set; }
        public string? RequestDescription { get; set; }
        public string? Reason { get; set; }
        public string? Benefit { get; set; }
        public string? Purpose { get; set; }
        public string? Alternate { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }
        public string? Title { get; set; }
        [Column("BCM_CM_stages_RequestId")]
        public long? BcmCmStagesRequestId { get; set; }
        [Column("BCM_CM_ApprovalSateId")]
        public long? BcmCmApprovalSateId { get; set; }
    }
}
