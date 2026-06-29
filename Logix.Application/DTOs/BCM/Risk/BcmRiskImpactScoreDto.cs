using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_ImpactScore")]
    public partial class BcmRiskImpactScoreDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public long? Score { get; set; }

        public string? Color { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmRiskImpactScoreEditDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public long? Score { get; set; }

        public string? Color { get; set; }
    }
    public partial class BcmRiskImpactScoreFilterDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public long? Score { get; set; }

        public string? Color { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
