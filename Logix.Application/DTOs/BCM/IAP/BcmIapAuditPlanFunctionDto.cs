using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.IAP
{
    [Table("BCM_IAP_AuditPlanFunction")]
    public partial class BcmIapAuditPlanFunctionDto
    {
        public long Id { get; set; }

        public long? FunctionId { get; set; }

        public bool? IsDeleted { get; set; }
    }
    public partial class BcmIapAuditPlanFunctionEditDto
    {
        public long Id { get; set; }

        public long? FunctionId { get; set; }

    }
    public partial class BcmIapAuditPlanFunctionFilterDto
    {
        public long? FunctionId { get; set; }

    }

}
