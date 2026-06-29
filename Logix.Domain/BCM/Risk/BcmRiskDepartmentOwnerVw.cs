using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Risk
{
    [Keyless]
    public partial class BcmRiskDepartmentOwnerVw
    {
        public long Id { get; set; }

        public long? DepartmentId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public long? Risksid { get; set; }

        public string? RiskName { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
