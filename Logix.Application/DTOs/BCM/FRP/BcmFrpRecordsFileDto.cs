using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Application.DTOs.BCM.FRP
{
    [Table("BCM_FRP_RecordsFiles")]
    public partial class BcmFrpRecordsFileDto
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? Description { get; set; }

        public long? RecordType { get; set; }

        [Unicode(false)]
        public string? StoredLocation { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmFrpRecordsFileEditDto
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? Description { get; set; }

        public long? RecordType { get; set; }

        [Unicode(false)]
        public string? StoredLocation { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
    }
    public partial class BcmFrpRecordsFileFilterDto
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? Description { get; set; }

        public long? RecordType { get; set; }

        [Unicode(false)]
        public string? StoredLocation { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
