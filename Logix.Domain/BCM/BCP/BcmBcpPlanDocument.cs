using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Framework;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_PlanDocuments")]
    public partial class BcmBcpPlanDocument : BaseTraceEntity //BcmBcpPlanDocument 
    {
        public long? BcmBcpPlanId { get; set; } //BcmBcpPlan
        public long? BcmDocumentId { get; set; } //BcmDocument

        public virtual BcmBcpPlan? BcmBcpPlan { get; set; }
        public virtual BcmDocument? BcmDocument { get; set; }
    }
}
