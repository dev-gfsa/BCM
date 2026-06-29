using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.ITDRP
{
    [Keyless]
    public partial class BcmItdrRelatedPlanVw
    {
        public long Id { get; set; }

        [Column("ITDRPlanId")]
        public long? ItdrplanId { get; set; }

        public long? Planid { get; set; }

        public string? PlanName { get; set; }

        public string? PlanDescription { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Objective { get; set; }

        public string? Policy { get; set; }

        public long? ApprovalState { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ApprovalDate { get; set; }

        public bool? IsDeleted { get; set; }

        public long? PlanTypeId { get; set; }

        public string? PlansTypesName { get; set; }

        public string? PlansTypesDescription { get; set; }
    }

}
