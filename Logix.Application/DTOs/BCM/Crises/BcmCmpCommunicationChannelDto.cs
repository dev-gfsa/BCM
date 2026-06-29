using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpCommunicationChannelDto
    {


        [Key]
        public long Id { get; set; }
        public string? Name { get; set; }
        public long? CommTeam { get; set; }
        public long? AudianceId { get; set; }
        [Column("WCPId")]
        public long? Wcpid { get; set; }
        public long? PlanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class CommunicationChannel
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public long? CommTeam { get; set; } 
        [Column("Team_Comm")]
        public string? TeamComm { get; set; }

        [Column("WCPlan")]
        public string? Wcplan { get; set; }
        [Column("WCPId")]
        public long? Wcpid { get; set; }
        public long? PlanId { get; set; }

        public string? Audiance { get; set; }


    }

    public class BcmCmpCommunicationChannelAddDto
    {
        public long? Id { get; set; }

        [Required]
        public string? Name { get; set; } = null!;
        //[Required]
        //[Range(1, Int64.MaxValue)]
        public long? CommTeam { get; set; }


        public long? Wcpid { get; set; }

        [Required]
        [Range(1, Int64.MaxValue)]
        public long? PlanId { get; set; }

    }

    public class BcmCmpCommunicationChannelEditDto
    {

        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        public string? Name { get; set; } = null!;
        //[Required,Range(1,Int64.MaxValue)]
        public long? CommTeam { get; set; }


        public long? Wcpid { get; set; }

        [Required]
        [Range(1, Int64.MaxValue)]
        public long? PlanId { get; set; }

    }

    public class BcmCmpCommunicationChannelFilterDto
    {


        public string? Name { get; set; } = "";

        public long? CommTeam { get; set; } = 0;

        public long? AudianceId { get; set; } = 0;

        public long? Wcpid { get; set; } = 0;

        public long? PlanId { get; set; } = 0;

    }
}
