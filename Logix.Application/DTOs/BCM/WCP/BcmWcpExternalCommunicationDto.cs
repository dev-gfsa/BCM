using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.WCP
{
    [Table("BCM_WCP_ExternalCommunication")]
    public class BcmWcpExternalCommunicationDto

    {
        [Key]
        public long Id { get; set; }

        public string? Name { get; set; }

        public long? AudianceTypeId { get; set; }

        public long? ResponsibleTeamId { get; set; }

        [Column("WCPlanId")]
        public long? WcplanId { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmWcpExternalCommunicationAddDto
    {
        [Key]
        public long Id { get; set; }

        public string? Name { get; set; }

        public long? AudianceTypeId { get; set; }

        public long? ResponsibleTeamId { get; set; }

        [Column("WCPlanId")]
        public long? WcplanId { get; set; }
        public bool? IsDeleted { get; set; }

    }


    public class BcmWcpExternalCommunicationEditDto
    {
        [Key]
        public long Id { get; set; }

        public string? Name { get; set; }

        public long? AudianceTypeId { get; set; }

        public long? ResponsibleTeamId { get; set; }

        [Column("WCPlanId")]
        public long? WcplanId { get; set; }
    }

    public class BcmWcpExternalCommunicationFilterDto
    {
        [Key]
        public long Id { get; set; }

        public string? Name { get; set; }

        public long? AudianceTypeId { get; set; }

        public long? ResponsibleTeamId { get; set; }

        [Column("WCPlanId")]
        public long? WcplanId { get; set; }
        public bool? IsDeleted { get; set; }

    }
}
