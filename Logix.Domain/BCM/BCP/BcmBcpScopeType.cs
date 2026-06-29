using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_ScopeTypes")]
    public partial class BcmBcpScopeType : BaseTraceEntity //BcmBcpScopeType 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }

    }
}
