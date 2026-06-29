using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.FRP
{
    [Table("BCM_FRP_ExternalContactList")]
    public partial class BcmFrpExternalContactListDto
    {
        public long Id { get; set; }

        public long? Vendor { get; set; }

        public long? ContactType { get; set; }

        public string? ContactPerson { get; set; }

        public string? ContactDesignation { get; set; }

        public string? Mobile { get; set; }

        public string? Email { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmFrpExternalContactListEditDto
    {
        public long Id { get; set; }

        public long? Vendor { get; set; }

        public long? ContactType { get; set; }

        public string? ContactPerson { get; set; }

        public string? ContactDesignation { get; set; }

        public string? Mobile { get; set; }

        public string? Email { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
    }
    public partial class BcmFrpExternalContactListFilterDto
    {
        public long Id { get; set; }

        public long? Vendor { get; set; }

        public long? ContactType { get; set; }

        public string? ContactPerson { get; set; }

        public string? ContactDesignation { get; set; }

        public string? Mobile { get; set; }

        public string? Email { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
