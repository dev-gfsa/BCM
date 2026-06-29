using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.WCP
{
    [Table("BCM_WCP_CommunicationEntity")]
    public class BcmWcpCommunicationEntityDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }
    }


    public class BcmWcpCommunicationEntityAddDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }

        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }

    }


    public class BcmWcpCommunicationEntityEditDto

    {

        public long Id { get; set; }
        public string? Name { get; set; }

        public string? Description { get; set; }



    }

    public class BcmWcpCommunicationEntityFilterDto
    {
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }

    }
}
