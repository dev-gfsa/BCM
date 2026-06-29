using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Risk
{
    [Table("BCM_Risk_TreatmentFollowUp")]
    public partial class BcmRiskTreatmentFollowUp
    {
        [Key]
        public long Id { get; set; }

        public string? Comments { get; set; }

        public string? FollowUpActivity { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? FollowUpDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? NextReviewDate { get; set; }

        public long? FollowerNameId { get; set; }
        [Range(1, 100, ErrorMessage = "Progress must be between 1 and 100.")]
        public long? Progress { get; set; }

        public long? RiskTreatmentId { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
