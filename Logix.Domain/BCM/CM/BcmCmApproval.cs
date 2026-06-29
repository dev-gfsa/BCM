using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.CM
{
    [Table("BCM_CM_Approvals")]
    public partial class BcmCmApproval
    {
        [Key]
        public long Id { get; set; }

        [Column("request_Id")]
        public long RequestId { get; set; }

        public long? RequeStagesId { get; set; }

        public long EmployeeId { get; set; }

        [Column("Event_Date")]
        public string EventDate { get; set; } = null!;

        public long? CreatedBy { get; set; }

        public DateTime CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool IsDeleted { get; set; }

        public string? Nots { get; set; }

        [Column("requestStatusId")]
        public long? RequestStatusId { get; set; }
    }

}
