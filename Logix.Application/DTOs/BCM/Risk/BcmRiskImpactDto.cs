using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_Impact")]
    public partial class BcmRiskImpactDto
    {
        public long Id { get; set; }

        public long? RiskImpactsCategoryId { get; set; }

        public long? ImpactratingId { get; set; }

        public long? Risksid { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmRiskImpactEditDto
    {
        public long Id { get; set; }

        public long? RiskImpactsCategoryId { get; set; }

        public long? ImpactratingId { get; set; }

        public long? Risksid { get; set; }
    }
    public partial class BcmRiskImpactFilterDto
    {
        public long? Id { get; set; }

        public long? RiskImpactsCategoryId { get; set; }

        public long? ImpactratingId { get; set; }

        public long? Risksid { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
