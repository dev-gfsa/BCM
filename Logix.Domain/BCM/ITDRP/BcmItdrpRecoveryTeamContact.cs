using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.ITDRP
{
    [Table("BCM_ITDRP_RecoveryTeamContact")]
    public partial class BcmItdrpRecoveryTeamContact
    {
        [Key]
        public long Id { get; set; }

        [Column("ITDRPlanId")]
        public long? ItdrplanId { get; set; }

        public long? PersonInchargeId { get; set; }

        public long? ContactLevel { get; set; }

        [Column("ITServiceId")]
        public long? ItserviceId { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }


}
