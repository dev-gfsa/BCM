using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.WCP
{
    [Table("BCM_WCP_RecordsDocs")]
    public class BcmWcpRecordsDocDto
    {

        public long Id { get; set; }
        public string? Name { get; set; }
        public string? RetentionTime { get; set; }

        public string? RecordLocationUrl { get; set; }
        public string? DisposalMode { get; set; }
        public long? AuthorityForDisposalId { get; set; }
        public long? ResponsibleTeam { get; set; }
        public long? WcplanId { get; set; }
        public bool? IsDeleted { get; set; }
    }


    public class BcmWcpRecordsDocAddDto
    {


        public string? Name { get; set; }

        public string? RetentionTime { get; set; }

        public string? RecordLocationUrl { get; set; }
        public string? DisposalMode { get; set; }
        public long? AuthorityForDisposalId { get; set; }
        public long? ResponsibleTeam { get; set; }
        public long? WcplanId { get; set; }
        public bool? IsDeleted { get; set; }


    }


    public class BcmWcpRecordsDocEditDto

    {


        public long Id { get; set; }



        public string? Name { get; set; }

        public string? RetentionTime { get; set; }

        public string? RecordLocationUrl { get; set; }
        public string? DisposalMode { get; set; }
        public long? AuthorityForDisposalId { get; set; }
        public long? ResponsibleTeam { get; set; }

        public long? WcplanId { get; set; }



    }


    public class BcmWcpRecordsDocFilterDto
    {
        public string? Name { get; set; }
        public string? RetentionTime { get; set; }
        public string? RecordLocationUrl { get; set; }
        public string? DisposalMode { get; set; }
        // public long? AuthorityForDisposalId { get; set; }
        //public long? ResponsibleTeam { get; set; }
        public long? WcplanId { get; set; }
        public bool? IsDeleted { get; set; }
    }




}
