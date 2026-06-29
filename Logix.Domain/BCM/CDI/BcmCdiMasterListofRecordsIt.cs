using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.CDI
{
    [Table("BCM_CDI_MasterListofRecordsIT")]
    public partial class BcmCdiMasterListofRecordsIt
    {
        [Key]
        public long Id { get; set; }
        [Unicode(false)]
        public string? SerialNo { get; set; }
        [Unicode(false)]
        public string? Description { get; set; }
        [Unicode(false)]
        public string? FormatNo { get; set; }
        public long? ResponsibilityId { get; set; }
        public long? StorageType { get; set; }
        public long? StorageLoactionId { get; set; }
        [Unicode(false)]
        public string? RetentionPeriod { get; set; }
        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }

    }
}
