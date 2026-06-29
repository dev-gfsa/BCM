using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.WCP
{
    [Table("BCM_WCP_RelatedDocuements")]
    public class BcmWcpRelatedDocuementDto
    {
        public long Id { get; set; }
        public long? DocumentId { get; set; }
        public string? Description { get; set; }

        public long? WcplanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmWcpRelatedDocuementAddDto

    {


        public long? DocumentId { get; set; }
        public string? Description { get; set; }



        public long? WcplanId { get; set; }
    }


    public class BcmWcpRelatedDocuementEditDto

    {


        public long Id { get; set; }


        public long? DocumentId { get; set; }
        public string? Description { get; set; }



        public long? WcplanId { get; set; }

    }

    public class BcmWcpRelatedDocuementFilterDto
    {

        public long? DocumentId { get; set; }
        public string? Description { get; set; }
        public long? WcplanId { get; set; }




    }

}


