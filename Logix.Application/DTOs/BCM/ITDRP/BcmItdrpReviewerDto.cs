namespace Logix.Application.DTOs.BCM.ITDRP
{
    public partial class BcmItdrpReviewerDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? ReviewerId { get; set; }
        public string? Decription { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmItdrpReviewerEditDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? ReviewerId { get; set; }
        public string? Decription { get; set; }
    }
    public partial class BcmItdrpReviewerFilterDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? ReviewerId { get; set; }
        public string? Decription { get; set; }
        public bool? IsDeleted { get; set; }
    }


}
