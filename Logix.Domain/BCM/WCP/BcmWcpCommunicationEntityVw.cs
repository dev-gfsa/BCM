using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.WCP
{
    [Keyless]
    public partial class BcmWcpCommunicationEntityVw
    {
        public long? Id { get; set; }

        public string? Name { get; set; }

        public string? TargetName { get; set; }

        public string? Description { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
