using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Risk
{
    [Keyless]
    public partial class BcmRiskRelatedPolicyVw
    {
        public long Id { get; set; }

        public long? Policyid { get; set; }

        public string? Name { get; set; }

        public string? DateCreated { get; set; }

        public string? Version { get; set; }

        public string? DateApproved { get; set; }

        public string? PolicyStatement { get; set; }

        public string? FinancialYear { get; set; }

        public long? Risksid { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
