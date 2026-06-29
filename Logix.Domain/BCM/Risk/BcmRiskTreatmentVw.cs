using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Risk
{
    [Keyless]
    public partial class BcmRiskTreatmentVw
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("owner")]
        public long? Owner { get; set; }

        public string? OwnerName { get; set; }
        public string? OwnerEmail { get; set; }
        public string? OwnerMobile { get; set; }
        public string? OwnerAddress { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? Targetdate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? StartDate { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? EndDate { get; set; }

        public long? Progress { get; set; }

        public long? CurrentState { get; set; }

        [Column("TSName")]
        public string? Tsname { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? NextReviewDate { get; set; }

        public decimal? Budget { get; set; }

        [StringLength(50)]
        public string? ApprovalState { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ApprovalDate { get; set; }
        public long? Approver { get; set; }
        public string? ApproverName { get; set; }
        public string? ApproverEmail { get; set; }
        public string? ApproverMobile { get; set; }
        public string? ApproverAddress { get; set; }

        public long? Risksid { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
