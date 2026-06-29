using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_RelatedPolicy")]
    public partial class BcmRiskRelatedPolicyDto
    {
        public long Id { get; set; }

        public long? Policyid { get; set; }

        public long? Risksid { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmRiskRelatedPolicyEditDto
    {
        public long Id { get; set; }

        public long? Policyid { get; set; }

        public long? Risksid { get; set; }
    }
    public partial class BcmRiskRelatedPolicyFilterDto
    {
        public long Id { get; set; }

        public long? Policyid { get; set; }

        public long? Risksid { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
