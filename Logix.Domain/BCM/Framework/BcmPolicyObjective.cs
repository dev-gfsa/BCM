using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_PolicyObjectives")]
    public partial class BcmPolicyObjective : BaseTraceEntity //BcmPolicyObjective 
    {
        public string? Name { get; set; }

        public long? BcmPolicyId { get; set; } //BcmPolicy
        public virtual BcmPolicy? BcmPolicy { get; set; }
    }
}
