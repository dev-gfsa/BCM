using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risks")]
    public partial class BcmRiskDto
    {
        public long? Id { get; set; }

        public string? RiskName { get; set; }

        public string? ContextualIssues { get; set; }

        public long? ContextCategoryid { get; set; }

        public long? EnvironmentType { get; set; }

        public long? RiskPriority { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateIdentified { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmRiskEditDto
    {
        public long Id { get; set; }

        public string? RiskName { get; set; }

        public string? ContextualIssues { get; set; }

        public long? ContextCategoryid { get; set; }

        public long? EnvironmentType { get; set; }

        public long? RiskPriority { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateIdentified { get; set; }
    }
    public partial class BcmRiskFilterDto
    {
        public long? Id { get; set; }

        public string? RiskName { get; set; }

        public string? ContextualIssues { get; set; }

        public long? ContextCategoryid { get; set; }

        public long? EnvironmentType { get; set; }

        public long? RiskPriority { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateIdentified { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
