using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.ITDRP
{
    public partial class BcmItdrpPlanDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Objective { get; set; }

        public string? Policy { get; set; }

        public long? ApprovalState { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ApprovalDate { get; set; }

        [Column("ITServiceId")]
        public long? ItserviceId { get; set; }

        public long? ProcessId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmItdrpPlanEditDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Objective { get; set; }

        public string? Policy { get; set; }

        public long? ApprovalState { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ApprovalDate { get; set; }

        [Column("ITServiceId")]
        public long? ItserviceId { get; set; }

        public long? ProcessId { get; set; }
    }
    public partial class BcmItdrpPlanFilterDto
    {
        public long? Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Objective { get; set; }

        public string? Policy { get; set; }

        public long? ApprovalState { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ApprovalDate { get; set; }

        [Column("ITServiceId")]
        public long? ItserviceId { get; set; }

        public long? ProcessId { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
