using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCP
{
    [Keyless]
    public partial class BcmBcpRecoveryStepTeamsVw
    {
        public long Id { get; set; }

        public long? BcmTeamId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Responsibilities { get; set; }

        public long? BcmBcpRecoveryActivityStepId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
