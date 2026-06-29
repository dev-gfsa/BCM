namespace Logix.Application.DTOs.BCM.ITDRP
{
    public partial class BcmItdrpRecoveryStepDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public string? StepDiscription { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmItdrpRecoveryStepEditDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public string? StepDiscription { get; set; }
    }
    public partial class BcmItdrpRecoveryStepFilterDto
    {
        public long? Id { get; set; }
        public long? ItdrplanId { get; set; }
        public string? StepDiscription { get; set; }
        public bool? IsDeleted { get; set; }
    }


}
