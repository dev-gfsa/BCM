using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.ITDRP
{
    [Table("BCM_ITDRP_RelatedDocuments")]
    public partial class BcmItdrpRelatedDocument
    {
        [Key]
        public long Id { get; set; }
        [Column("ITDRPlanId")]
        public long? ItdrplanId { get; set; }
        public long? DocId { get; set; }
        public string? DocName { get; set; }
        public long? CreateBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }


    }
}
