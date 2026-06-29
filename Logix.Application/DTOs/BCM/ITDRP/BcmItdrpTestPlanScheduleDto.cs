namespace Logix.Application.DTOs.BCM.ITDRP
{
    public partial class BcmItdrpTestPlanScheduleDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public int? Year { get; set; }
        public int? HalfYear { get; set; }
        public long? RecoveryTestTypeId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmItdrpTestPlanScheduleEditDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public int? Year { get; set; }
        public int? HalfYear { get; set; }
        public long? RecoveryTestTypeId { get; set; }
    }
    public partial class BcmItdrpTestPlanScheduleFilterDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public int? Year { get; set; }
        public int? HalfYear { get; set; }
        public long? RecoveryTestTypeId { get; set; }
        public bool? IsDeleted { get; set; }
    }


}
