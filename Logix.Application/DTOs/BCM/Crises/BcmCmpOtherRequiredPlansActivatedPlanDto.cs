using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpOtherRequiredPlansActivatedPlanDto
    {
        public long Id { get; set; }
        public long? PlanType { get; set; }
        public long? PlanId { get; set; } // BCM_BCP_PLan
        public long? BcmPlanId { get; set; } // BcmCmpCrisisEventManagementPlan

        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpOtherRequiredPlansActivatedPlanAddDto
    {

        public long? PlanType { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? PlanId { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmPlanId { get; set; }

    }


    public class BcmCmpOtherRequiredPlansActivatedPlanEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        public long? PlanType { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? PlanId { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmPlanId { get; set; }

    }

    public class BcmCmpOtherRequiredPlansActivatedPlanFilterDto
    {

        public long? PlanType { get; set; } = 0;
        public long? PlanId { get; set; } = 0;
        public long? BcmPlanId { get; set; } = 0;

    }
}
