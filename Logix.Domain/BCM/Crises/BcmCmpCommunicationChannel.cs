using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_CommunicationChannels")]
    public partial class BcmCmpCommunicationChannel
    {
        [Key]
        public long Id { get; set; }
        public string? Name { get; set; }
        public long? CommTeam { get; set; } //BcmTeamId

        [Column("WCPId")]
        public long? Wcpid { get; set; } //BcmWcplanId
        public long? PlanId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
