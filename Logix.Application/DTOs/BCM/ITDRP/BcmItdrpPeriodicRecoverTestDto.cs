namespace Logix.Application.DTOs.BCM.ITDRP
{
    public partial class BcmItdrpPeriodicRecoverTestDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? RecoveryTestTypeId { get; set; }
        public string? Objective { get; set; }
        public string? ServicesCovered { get; set; }
        public long? Location { get; set; }
        public string? Frequency { get; set; }
        public string? Process { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmItdrpPeriodicRecoverTestEditDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? RecoveryTestTypeId { get; set; }
        public string? Objective { get; set; }
        public string? ServicesCovered { get; set; }
        public long? Location { get; set; }
        public string? Frequency { get; set; }
        public string? Process { get; set; }
    }
    public partial class BcmItdrpPeriodicRecoverTestFilterDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? RecoveryTestTypeId { get; set; }
        public string? Objective { get; set; }
        public string? ServicesCovered { get; set; }
        public long? Location { get; set; }
        public string? Frequency { get; set; }
        public string? Process { get; set; }
        public bool? IsDeleted { get; set; }
    }


}
