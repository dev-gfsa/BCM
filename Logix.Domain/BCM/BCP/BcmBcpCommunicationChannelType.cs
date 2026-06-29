using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_CommunicationChannelTypes")]
    public partial class BcmBcpCommunicationChannelType : BaseTraceEntity //BcmBcpCommunicationChannelType 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }

    }
}
