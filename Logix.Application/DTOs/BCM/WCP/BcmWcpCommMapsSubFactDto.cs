using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.WCP
{
    [Table("BCM_WCP_CommMapsSubFacts")]
    public class BcmWcpCommMapsSubFactDto
    {
        public long Id { get; set; }
        public string? Name { get; set; } = null!;
        public string? Description { get; set; }
        public long? FactId { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmWcpCommMapsSubFactAddDto
    {

        public string? Name { get; set; } = null!;
        public string? Description { get; set; }
        public long? FactId { get; set; }



    }


    public class BcmWcpCommMapsSubFactEditDto

    {

        public long Id { get; set; }

        public string? Name { get; set; } = null!;
        public string? Description { get; set; }

        public long? FactId { get; set; }

    }

    public class BcmWcpCommMapsSubFactFilterDto
    {

        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? FactId { get; set; }




    }


}

