using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_Policies")]
    public partial class BcmPolicy : BaseTraceEntity //BcmPolicies Policy
    {
        public string? Name { get; set; }
        //public string? Title { get; set; }
        public string? DateCreated { get; set; }
        public string? Version { get; set; }
        public string? DateApproved { get; set; }
        public string? PolicyStatement { get; set; }
        public string? FinancialYear { get; set; }
    }
}
