namespace Logix.Application.DTOs.BCM.Main
{
    public partial class BcmPlansTypeDto
    {
        public long Id { get; set; }

        public string? PlansTypesName { get; set; }

        public string? PlansTypesDescription { get; set; }

        public bool? IsDeleted { get; set; }
    }
    public partial class BcmPlansTypeEditDto
    {
        public long Id { get; set; }

        public string? PlansTypesName { get; set; }

        public string? PlansTypesDescription { get; set; }
    }
    public partial class BcmPlansTypeFilterDto
    {
        public long Id { get; set; }

        public string? PlansTypesName { get; set; }

        public string? PlansTypesDescription { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
