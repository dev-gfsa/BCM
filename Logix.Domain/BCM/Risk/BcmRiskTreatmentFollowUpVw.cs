using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Risk
{
    [Keyless]
    public partial class BcmRiskTreatmentFollowUpVw
    {
        public long Id { get; set; }

        public string? Comments { get; set; }

        public string? FollowUpActivity { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? FollowUpDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? NextReviewDate { get; set; }

        public long? FollowerNameId { get; set; }

        public string? Name { get; set; }

        public long? Progress { get; set; }

        public long? RiskTreatmentId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
