using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.WCP

{
    [Table("BCM_WCP_SocialMediaCommunicationDuringCrises")]
    public partial class BcmWcpSocialMediaCommunicationDuringCrises
    {
        [Key]
        public long Id { get; set; }

        public long SocialMediaId { get; set; }

        [Unicode(false)]
        public string? SocialMediaMsg { get; set; }

        public long? CommSpokeManId { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? TimeofCommunication { get; set; }

        [Column("WCPlanId")]
        public long WcplanId { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
