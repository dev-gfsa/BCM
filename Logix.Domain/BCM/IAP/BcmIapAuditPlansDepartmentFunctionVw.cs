using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.IAP
{
    [Keyless]
    public partial class BcmIapAuditPlansDepartmentFunctionVw
    {
        public long Id { get; set; }

        public long? AuidtFor { get; set; }

        [Column("name")]
        public string? Name { get; set; }

        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
