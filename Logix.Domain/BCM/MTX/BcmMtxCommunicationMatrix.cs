using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.MTX
{
    [Table("BCM_MTX_CommunicationMatrix")]
    public partial class BcmMtxCommunicationMatrix
    {
        [Key]
        public long Id { get; set; }

        public long? TypeofDisruption { get; set; }

        [Unicode(false)]
        public string? Disruption { get; set; }

        [Unicode(false)]
        public string? Responsibility { get; set; }

        public long? ExternalInternal { get; set; }

        [Unicode(false)]
        public string? InterestedParty { get; set; }

        [Unicode(false)]
        public string? Communication { get; set; }

        [StringLength(50)]
        [Unicode(false)]
        public string? WhenTime { get; set; }

        [Unicode(false)]
        public string? ModeofCommunication { get; set; }

        [StringLength(20)]
        [Unicode(false)]
        public string? PhoneNo { get; set; }

        [StringLength(320)]
        [Unicode(false)]
        public string? EmailAddress { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
