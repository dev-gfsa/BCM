using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.BCP
{
    [Table("BCM_BCP_InitialResponse")]
    public partial class BcmBcpInitialResponseDto
    {
        public long Id { get; set; }

        public string? StepActionName { get; set; }

        public string? StepActionDetails { get; set; }

        public long? TimeFrame { get; set; }

        public long? ActiveStep { get; set; }

        public long? PlanId { get; set; }


        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcpInitialResponseEditDto
    {
        public long Id { get; set; }

        public string? StepActionName { get; set; }

        public string? StepActionDetails { get; set; }

        public long? TimeFrame { get; set; }

        public long? ActiveStep { get; set; }

        public long? PlanId { get; set; }
    }
    public partial class BcmBcpInitialResponseFilterDto
    {
        public long? Id { get; set; }

        public string? StepActionName { get; set; }

        public string? StepActionDetails { get; set; }

        public long? TimeFrame { get; set; }

        public long? ActiveStep { get; set; }

        public long? PlanId { get; set; }


        public bool? IsDeleted { get; set; }
    }

}
