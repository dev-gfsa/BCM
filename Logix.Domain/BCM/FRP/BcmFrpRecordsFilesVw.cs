using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{
    [Keyless]
    public partial class BcmFrpRecordsFilesVw
    {
        public long Id { get; set; }

        [Unicode(false)]
        public string? Description { get; set; }

        public long? RecordType { get; set; }

        public string? RecordName { get; set; }

        [Unicode(false)]
        public string? StoredLocation { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
