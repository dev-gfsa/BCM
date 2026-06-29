using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.BCP
{
    [Table("BCM_BCP_CommunicationChannelsModes")]
    public partial class BcmBcpCommunicationChannelsModeDto
    {
        public long Id { get; set; }

        public long? ChannelTypeId { get; set; }

        public long? CommId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcpCommunicationChannelsModeEditDto
    {
        public long Id { get; set; }

        public long? ChannelTypeId { get; set; }

        public long? CommId { get; set; }
    }
    public partial class BcmBcpCommunicationChannelsModeFilterDto
    {
        public long Id { get; set; }

        public long? ChannelTypeId { get; set; }

        public long? CommId { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
