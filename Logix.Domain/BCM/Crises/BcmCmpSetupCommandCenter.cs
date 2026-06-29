using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_SetupCommandCenter")]
    public partial class BcmCmpSetupCommandCenter
    {
        [Key]
        public long Id { get; set; }
        public string? Requirment { get; set; }
        public long? ResponsibleTeam { get; set; }
        public long? PrimaryContact { get; set; }
        public long? SecondaryContact { get; set; }
        public long? CommandCenterId { get; set; }

        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
