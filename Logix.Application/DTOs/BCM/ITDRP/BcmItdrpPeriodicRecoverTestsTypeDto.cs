namespace Logix.Application.DTOs.BCM.ITDRP
{
    public partial class BcmItdrpPeriodicRecoverTestsTypeDto
    {
        public long Id { get; set; }
        public string? RecoveryTestTypeName { get; set; }
        public string? RecoveryTestTypeDescription { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmItdrpPeriodicRecoverTestsTypeEditDto
    {
        public long Id { get; set; }
        public string? RecoveryTestTypeName { get; set; }
        public string? RecoveryTestTypeDescription { get; set; }
    }
    public partial class BcmItdrpPeriodicRecoverTestsTypeFilterDto
    {
        public long Id { get; set; }
        public string? RecoveryTestTypeName { get; set; }
        public string? RecoveryTestTypeDescription { get; set; }
        public bool? IsDeleted { get; set; }
    }


}
