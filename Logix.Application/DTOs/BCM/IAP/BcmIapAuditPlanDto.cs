using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.IAP
{
    [Table("BCM_IAP_AuditPlans")]
    public partial class BcmIapAuditPlanDto
    {
        public long Id { get; set; }

        public long? AuidtFor { get; set; }

        public long? FunctiondepartmentId { get; set; }

        public bool? IsDeleted { get; set; }
    }
    public partial class BcmIapAuditPlanAddDto
    {
       // public long? Id { get; set; }

        public long? AuidtFor { get; set; }

        public long? FunctiondepartmentId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public partial class BcmIapAuditPlanEditDto
    {
        public long Id { get; set; }

        public long? AuidtFor { get; set; }

        public long? FunctiondepartmentId { get; set; }

    }
    public partial class BcmIapAuditPlanFilterDto
    {
        public long? Id { get; set; }

        public long? AuidtFor { get; set; }

        public long? FunctiondepartmentId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
