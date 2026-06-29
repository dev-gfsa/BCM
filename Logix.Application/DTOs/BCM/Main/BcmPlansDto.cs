namespace Logix.Application.DTOs.BCM.Main
{
    public partial class BcmPlansDto
    {
        public long Id { get; set; }

        public string? PlanName { get; set; }

        public string? PlanDescription { get; set; }

        public long? PlanTypeId { get; set; }

        public bool? IsDeleted { get; set; }
    }
    public partial class BcmPlansEditDto
    {
        public long Id { get; set; }

        public string? PlanName { get; set; }

        public string? PlanDescription { get; set; }

        public long? PlanTypeId { get; set; }
    }
    public partial class BcmPlansFilterDto
    {
        public long Id { get; set; }

        public string? PlanName { get; set; }

        public string? PlanDescription { get; set; }

        public long? PlanTypeId { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
