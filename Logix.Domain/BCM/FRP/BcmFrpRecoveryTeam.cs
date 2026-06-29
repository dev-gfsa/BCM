using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.FRP
{
    [Table("BCM_FRP_RecoveryTeams")]
    public partial class BcmFrpRecoveryTeam
    {
        [Key]
        public long Id { get; set; }

        public long? TeamId { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
