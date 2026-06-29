using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCA
{
    public partial class BcmBcaImprovementActionPlanDetailDto
    {
        public long Id { get; set; }
        public long? ImprovementActionPlanId { get; set; }
        public string? ActionDescription { get; set; }
        [Column("RESPONSIBLE")]
        public long? Responsible { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? PlanedStartDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? PlanedEndDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ActualStartDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ActualEndDate { get; set; }
        [Column("STATUS")]
        [Range(1, 100, ErrorMessage = "Status must be between 1 and 100.")]
        public long? Status { get; set; }

        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcaImprovementActionPlanDetailEditDto
    {
        public long Id { get; set; }
        public long? ImprovementActionPlanId { get; set; }
        public string? ActionDescription { get; set; }
        [Column("RESPONSIBLE")]
        public long? Responsible { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? PlanedStartDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? PlanedEndDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ActualStartDate { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ActualEndDate { get; set; }
        [Column("STATUS")]
        [Range(1, 100, ErrorMessage = "Status must be between 1 and 100.")]
        public long? Status { get; set; }

    }
    public partial class BcmBcaImprovementActionPlanDetailFilterDto
    {
        public long? Id { get; set; }
        public long? ImprovementActionPlanId { get; set; }
        public string? ActionDescription { get; set; }
        [Column("RESPONSIBLE")]
        public long? Responsible { get; set; }
        [Column("STATUS")]
        [Range(1, 100, ErrorMessage = "Status must be between 1 and 100.")]
        public long? Status { get; set; }

        public bool? IsDeleted { get; set; }
    }


}
