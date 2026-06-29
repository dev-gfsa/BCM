using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.WCP
{
    [Table("BCM_WCP_CommunicationMaps")]
    public class BcmWcpCommunicationMapDto
    {
        public long Id { get; set; }
        public long? AudianceTypeId { get; set; }
        public string? Category { get; set; }
        public string? Subject { get; set; }

        public DateTime? DateUpdate { get; set; }

        public string? ConcerQuestion { get; set; }

        public long? WcplanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmWcpCommunicationMapAddDto

    {

        public long? AudianceTypeId { get; set; }
        public string? Category { get; set; }
        public string? Subject { get; set; }

        public DateTime? DateUpdate { get; set; }

        public string? ConcerQuestion { get; set; }
        public long? WcplanId { get; set; }

    }


    public class BcmWcpCommunicationMapEditDto

    {



        public long Id { get; set; }


        public long? AudianceTypeId { get; set; }
        public string? Category { get; set; }
        public string? Subject { get; set; }

        public DateTime? DateUpdate { get; set; }

        public string? ConcerQuestion { get; set; }


        public long? WcplanId { get; set; }

    }

    public class BcmWcpCommunicationMapFilterDto
    {

        public long? AudianceTypeId { get; set; }
        public string? Category { get; set; }
        public string? Subject { get; set; }
        public DateTime? DateUpdate { get; set; }

        public string? ConcerQuestion { get; set; }

        public long? WcplanId { get; set; }




    }

}


