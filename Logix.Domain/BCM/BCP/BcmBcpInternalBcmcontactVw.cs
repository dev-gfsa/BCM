using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCP
{
    [Keyless]
    public partial class BcmBcpInternalBcmcontactVw
    {
        public long Id { get; set; }

        [Column("empid")]
        public long? Empid { get; set; }

        public string? EmployeeName { get; set; }

        public string? PositionName { get; set; }

        public long EmployeeId { get; set; }

        public string? DepartmentName { get; set; }

        public string? Remark { get; set; }

        public long? PlanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
