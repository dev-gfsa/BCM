using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.CM
{
    [Table("BCM_CM_ActionPlanDetails")]
    public partial class BcmCmActionPlanDetail
    {
        [Key]
        public long Id { get; set; }

        public string? Task { get; set; }

        public string? Responsibility { get; set; }

        public string? TargetDate { get; set; }

        public string? CompletionDate { get; set; }

        [Column("BCM_CM_ActionPlanId")]
        public long? BcmCmActionPlanId { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool IsDeleted { get; set; }

        [StringLength(50)]
        public string? StartDate { get; set; }

        [Column("BCM_CM_Request_Id")]
        public long? BcmCmRequestId { get; set; }

        [Column("Status_LookUp_Id")]
        public long? StatusLookUpId { get; set; }

        public string? Description { get; set; }

        [Column("BCM_Employees_Id")]
        public long? BcmEmployeesId { get; set; }
    }
}
