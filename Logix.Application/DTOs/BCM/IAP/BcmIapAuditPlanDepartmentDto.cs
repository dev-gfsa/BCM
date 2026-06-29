using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.IAP
{
    [Table("BCM_IAP_AuditPlanDepartment")]
    public partial class BcmIapAuditPlanDepartmentDto
    {
        public long Id { get; set; }

        public long? DepartmentId { get; set; }

        public bool? IsDeleted { get; set; }
    }
    public partial class BcmIapAuditPlanDepartmentEditDto
    {
        public long Id { get; set; }

        public long? DepartmentId { get; set; }

    }
    public partial class BcmIapAuditPlanDepartmentFilterDto
    {

        public long? DepartmentId { get; set; }

    }

}
