using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.IAP
{
    [Keyless]
    public partial class BcmIapAuditschedulevw
    {
        public long Id { get; set; }

        public bool? IsDeleted { get; set; }

        [Column("auditPlanId")]
        public long? AuditPlanId { get; set; }

        public long? Dept { get; set; }

        public string? DepartmentName { get; set; }

        public long? Location { get; set; }

        public string? LocationName { get; set; }

        public string? Duration { get; set; }

        [Column("AuditeeHOD")]
        public long? AuditeeHod { get; set; }

        public string? EmployeeName { get; set; }

        public string? Comments { get; set; }
    }
}
