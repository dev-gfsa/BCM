namespace Logix.Application.DTOs.BCA
{
    public partial class BcmBcaImprovementActionPlanPrepareDto
    {
        public long Id { get; set; }
        public long? ImprovementActionPlanId { get; set; }
        public DateTime? PrepareDate { get; set; }
        public long? ResponsibleforUpdationId { get; set; }
        public long? DesignationId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcaImprovementActionPlanPrepareEditDto
    {
        public long Id { get; set; }
        public long? ImprovementActionPlanId { get; set; }
        public DateTime? PrepareDate { get; set; }
        public long? ResponsibleforUpdationId { get; set; }
        public long? DesignationId { get; set; }
    }
    public partial class BcmBcaImprovementActionPlanPrepareFilterDto
    {
        public long Id { get; set; }
        public long? ImprovementActionPlanId { get; set; }
        public DateTime? PrepareDate { get; set; }
        public long? ResponsibleforUpdationId { get; set; }
        public long? DesignationId { get; set; }
        public bool? IsDeleted { get; set; }
    }


}
