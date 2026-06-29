using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{
    [Table("BCM_FRP_RecordsFiles")]
    public partial class BcmFrpRecordsFile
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

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
