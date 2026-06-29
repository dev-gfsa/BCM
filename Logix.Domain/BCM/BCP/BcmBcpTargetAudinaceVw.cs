using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCP
{
    [Keyless]
    public partial class BcmBcpTargetAudinaceVw
    {
        public long Id { get; set; }

        public long? AudianceId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public long? CommId { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
