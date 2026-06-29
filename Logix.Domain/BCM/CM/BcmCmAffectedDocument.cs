using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.CM
{
    [Table("BCM_CM_Affected_Documents")]
    public partial class BcmCmAffectedDocument
    {
        [Key]
        public long Id { get; set; }
        [Column("BCM_DocumentBy")]
        public long? BcmDocumentBy { get; set; }
        public string? Remark { get; set; }
        public long? ChgRequestId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }
    }
}
