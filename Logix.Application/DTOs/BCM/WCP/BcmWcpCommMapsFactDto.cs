using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.WCP
{
    [Table("BCM_WCP_CommMapsFacts")]
    public class BcmWcpCommMapsFactDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public long? CommMapId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmWcpCommMapsFactAddDto

    {
        public string? Name { get; set; }
        public string? Description { get; set; }

        public long? CommMapId { get; set; }

    }


    public class BcmWcpCommMapsFactEditDto

    {

        public long Id { get; set; }

        public string? Name { get; set; }
        public string? Description { get; set; }

        public long? CommMapId { get; set; }

    }

    public class BcmWcpCommMapsFactFilterDto
    {

        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? CommMapId { get; set; }




    }

}


