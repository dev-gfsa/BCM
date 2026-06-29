using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_PolicyRequirements")]
    public partial class BcmPolicyRequirement : BaseTraceEntity //BcmPolicyRequirement 
    {
        public string? Name { get; set; }

        public long? BcmPolicyId { get; set; } //BcmPolicy
        public virtual BcmPolicy? BcmPolicy { get; set; }
    }
}
