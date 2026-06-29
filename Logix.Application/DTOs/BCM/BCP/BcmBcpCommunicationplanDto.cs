using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.BCP
{
    [Table("BCM_BCP_Communicationplan")]
    public partial class BcmBcpCommunicationplanDto
    {
        public long Id { get; set; }

        public string? CommunicationChannelName { get; set; }

        public string? CommunicationGoal { get; set; }

        public string? KeyMessage { get; set; }

        public string? CommunicationFrequency { get; set; }

        public long? Owner { get; set; }

        public long? CommunicationType { get; set; }

        public long? PlanId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcpCommunicationplanEditDto
    {
        public long Id { get; set; }

        public string? CommunicationChannelName { get; set; }

        public string? CommunicationGoal { get; set; }

        public string? KeyMessage { get; set; }

        public string? CommunicationFrequency { get; set; }

        public long? Owner { get; set; }

        public long? CommunicationType { get; set; }

        public long? PlanId { get; set; }
    }
    public partial class BcmBcpCommunicationplanFilterDto
    {
        public long? Id { get; set; }

        public string? CommunicationChannelName { get; set; }

        public string? CommunicationGoal { get; set; }

        public string? KeyMessage { get; set; }

        public string? CommunicationFrequency { get; set; }

        public long? Owner { get; set; }

        public long? CommunicationType { get; set; }

        public long? PlanId { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
