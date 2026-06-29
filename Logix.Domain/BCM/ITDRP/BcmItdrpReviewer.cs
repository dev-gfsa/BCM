using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.ITDRP
{
    [Table("BCM_ITDRP_Reviewers")]
    public partial class BcmItdrpReviewer
    {
        [Key]
        public long Id { get; set; }
        [Column("ITDRPlanId")]
        public long? ItdrplanId { get; set; }
        public long? ReviewerId { get; set; }
        [Column("decription")]
        public string? Decription { get; set; }
        public long? CreateBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
