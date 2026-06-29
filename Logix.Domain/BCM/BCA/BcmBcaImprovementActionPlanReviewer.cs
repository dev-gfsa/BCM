using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCA
{
    [Table("BCM_BCA_ImprovementActionPlanReviewers")]
    public partial class BcmBcaImprovementActionPlanReviewer
    {
        [Key]
        public long Id { get; set; }
        public long? ImprovementActionPlanId { get; set; }
        public long? ReviewerId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ReviewDate { get; set; }
        public string? RevieweSign { get; set; }
        public long? CreateBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
