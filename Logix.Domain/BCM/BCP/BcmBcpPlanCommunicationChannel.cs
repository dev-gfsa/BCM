using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_PlanCommunicationChannels")]
    public partial class BcmBcpPlanCommunicationChannel : BaseTraceEntity //BcmBcpPlanCommunicationChannel 
    {
        public long? BcmBcpPlanId { get; set; } //BcmBcpPlan
        public long? BcmBcpCommunicationChannelTypeId { get; set; } //BcmBcpCommunicationChannelType

        public virtual BcmBcpPlan? BcmBcpPlan { get; set; }
        public virtual BcmBcpCommunicationChannelType? BcmBcpCommunicationChannelType { get; set; }
    }
}
