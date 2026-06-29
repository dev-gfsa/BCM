namespace Logix.Application.DTOs.BCM.ITDRP
{
    public partial class BcmItdrpApproverDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? ApproverId { get; set; }
        public string? Decription { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmItdrpApproverEditDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? ApproverId { get; set; }
        public string? Decription { get; set; }
    }
    public partial class BcmItdrpApproverFilterDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? ApproverId { get; set; }
        public string? Decription { get; set; }
        public bool? IsDeleted { get; set; }
    }


}
