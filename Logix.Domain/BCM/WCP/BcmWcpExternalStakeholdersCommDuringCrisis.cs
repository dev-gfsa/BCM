using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.WCP
{
    [Table("BCM_WCP_ExternalStakeholdersCommDuringCrises")]
    public partial class BcmWcpExternalStakeholdersCommDuringCrises
    {
        [Key]
        public long Id { get; set; }

        public long StakeholderId { get; set; }

        public long? ResponsibleForCommId { get; set; }

        [Unicode(false)]
        public string? CommMsg { get; set; }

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
