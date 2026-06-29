using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Application.DTOs.BCM.MTX
{
    [Table("BCM_MTX_CommunicationMatrix")]
    public partial class BcmMtxCommunicationMatrixDto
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
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmMtxCommunicationMatrixEditDto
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
    }
    public partial class BcmMtxCommunicationMatrixFilterDto
    {
        [Key]
        public long? Id { get; set; }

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
        public bool? IsDeleted { get; set; }
    }

}
