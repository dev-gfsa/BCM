using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCP
{
    [Keyless]
    public partial class BcmBcpRecoveryActivityPlansVw
    {
        public long Id { get; set; }

        public long? BcmBcpPlanId { get; set; }

        public long? BcmBcpRecoveryActivityId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
