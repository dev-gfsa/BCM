using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpCrisisEventManagementPlanDto
    {
        public long Id { get; set; }
        public long? PlanId { get; set; }
        public string? Description { get; set; }
        public long? CrisesEventId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpCrisisEventManagementPlanAddDto
    {

        [Required, Range(1, Int64.MaxValue)]
        public long? PlanId { get; set; }

        public string? Description { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? CrisesEventId { get; set; }
    }

    public class BcmCmpCrisisEventManagementPlanEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? PlanId { get; set; }

        public string? Description { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? CrisesEventId { get; set; }


    }

    public class BcmCmpCrisisEventManagementPlanFilterDto
    {
        public string Name { get; set; } = "";
        public long? PlanId { get; set; } = 0;
        public string? Description { get; set; } = "";
        public long? CrisesEventId { get; set; } = 0;


    }
}
