namespace Logix.Application.DTOs.BCM.ITDRP
{
    public partial class BcmItdrpRelatedPlanDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? Planid { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmItdrpRelatedPlanEditDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? Planid { get; set; }
    }
    public partial class BcmItdrpRelatedPlanFilterDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? Planid { get; set; }
        public bool? IsDeleted { get; set; }
    }


}
