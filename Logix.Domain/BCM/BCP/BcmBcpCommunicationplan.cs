using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_Communicationplan")]
    public partial class BcmBcpCommunicationplan
    {
        [Key]
        public long Id { get; set; }

        public string? CommunicationChannelName { get; set; }

        public string? CommunicationGoal { get; set; }

        public string? KeyMessage { get; set; }

        public string? CommunicationFrequency { get; set; }

        public long Owner { get; set; }

        public long CommunicationType { get; set; }

        public long? PlanId { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
