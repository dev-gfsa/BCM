using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.ITDRP
{
    [Table("BCM_ExternalCommunicationChannels")]
    public partial class BcmExternalCommunicationChannel
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? ExtCommunicationChannelName { get; set; } = null!;

        [Unicode(false)]
        public string? ExtComunicationChannelDescription { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
