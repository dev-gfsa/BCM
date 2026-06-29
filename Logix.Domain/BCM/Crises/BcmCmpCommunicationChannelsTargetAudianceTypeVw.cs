using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpCommunicationChannelsTargetAudianceTypeVw
    {
        public long Id { get; set; }
        public long? TargetAudianceTypeId { get; set; }
        public string? Name { get; set; }
        public long? CommunicationChanneId { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
