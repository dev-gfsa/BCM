using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.ITDRP
{
    public partial class BcmItdrpRecoveryTeamContactDto
    {
        public long Id { get; set; }

        [Column("ITDRPlanId")]
        public long? ItdrplanId { get; set; }

        public long? PersonInchargeId { get; set; }

        public long? ContactLevel { get; set; }

        [Column("ITServiceId")]
        public long? ItserviceId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmItdrpRecoveryTeamContactEditDto
    {
        public long Id { get; set; }

        [Column("ITDRPlanId")]
        public long? ItdrplanId { get; set; }

        public long? PersonInchargeId { get; set; }

        public long? ContactLevel { get; set; }

        [Column("ITServiceId")]
        public long? ItserviceId { get; set; }
    }
    public partial class BcmItdrpRecoveryTeamContactFilterDto
    {
        //public long? Id { get; set; }

        [Column("ITDRPlanId")]
        public long? ItdrplanId { get; set; }

        public long? PersonInchargeId { get; set; }

        public long? ContactLevel { get; set; }

        [Column("ITServiceId")]
        public long? ItserviceId { get; set; }
        public bool? IsDeleted { get; set; }
    }


}
