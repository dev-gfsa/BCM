namespace Logix.Application.DTOs.BCA
{
    public partial class BcmBcaImprovementActionPlanReviewerDto
    {
        public long Id { get; set; }
        public long? ImprovementActionPlanId { get; set; }
        public long? ReviewerId { get; set; }
        public DateTime? ReviewDate { get; set; }
        public string? RevieweSign { get; set; } = null!;
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcaImprovementActionPlanReviewerEditDto
    {
        public long Id { get; set; }
        public long? ImprovementActionPlanId { get; set; }
        public long? ReviewerId { get; set; }
        public DateTime? ReviewDate { get; set; }
        public string? RevieweSign { get; set; } = null!;
    }
    public partial class BcmBcaImprovementActionPlanReviewerFilterDto
    {
        public long? Id { get; set; }
        public long? ImprovementActionPlanId { get; set; }
        public long? ReviewerId { get; set; }
        public DateTime? ReviewDate { get; set; }
        public string? RevieweSign { get; set; }
        public bool? IsDeleted { get; set; }
    }


}
