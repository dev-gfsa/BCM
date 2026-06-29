using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.CDI
{
    [Keyless]
    public partial class BcmCdiMasterListofRecordsItVw
    {
        public long Id { get; set; }

        [Unicode(false)]
        public string? SerialNo { get; set; }

        [Unicode(false)]
        public string? Description { get; set; }

        [Unicode(false)]
        public string? FormatNo { get; set; }

        public long? ResponsibilityId { get; set; }

        public string? DepName { get; set; }

        public long? StorageType { get; set; }

        public string? StorageName { get; set; }

        public long? StorageLoactionId { get; set; }

        public string? LocName { get; set; }

        [Unicode(false)]
        public string? RetentionPeriod { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
