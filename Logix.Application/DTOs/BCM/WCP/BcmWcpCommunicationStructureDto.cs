using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.WCP
{
    [Table("BCM_WCP_CommunicationStructure")]
    public class BcmWcpCommunicationStructureDto
    {
        public long Id { get; set; }

        public long? InfoTypeId { get; set; }

        public long? CommEntityId { get; set; }

        public long? IsRequired { get; set; }

        [Column("WCPlanId")]
        public long? WcplanId { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmWcpCommunicationStructureAddDto
    {
        public long Id { get; set; }

        public long? InfoTypeId { get; set; }

        public long? CommEntityId { get; set; }

        public long? IsRequired { get; set; }

        [Column("WCPlanId")]
        public long? WcplanId { get; set; }
        public bool? IsDeleted { get; set; }

    }


    public class BcmWcpCommunicationStructureEditDto
    {
        public long Id { get; set; }

        public long? InfoTypeId { get; set; }

        public long? CommEntityId { get; set; }

        public long? IsRequired { get; set; }

        [Column("WCPlanId")]
        public long? WcplanId { get; set; }
    }

    public class BcmWcpCommunicationStructureFilterDto
    {
        public long? Id { get; set; }
        public long? InfoTypeId { get; set; }
        public long? CommEntityId { get; set; }
        public long? IsRequired { get; set; }
        [Column("WCPlanId")]
        public long? WcplanId { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
