using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.BCP
{
    [Table("BCM_BCP_RelatedPlans")]
    public partial class BcmBcpRelatedPlanDto
    {
        public long Id { get; set; }

        public long? BcmPlanId { get; set; }

        public long? PlanId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcpRelatedPlanEditDto
    {
        public long Id { get; set; }

        public long? BcmPlanId { get; set; }

        public long? PlanId { get; set; }
    }
    public partial class BcmBcpRelatedPlanFilterDto
    {
        public long? Id { get; set; }

        public long? BcmPlanId { get; set; } = 0;

        public long? PlanId { get; set; } = 0;
       
    }

}
