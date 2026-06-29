using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.FRP
{
    [Table("BCM_FRP_ExternalContactList")]
    public partial class BcmFrpExternalContactList
    {
        [Key]
        public long Id { get; set; }

        public long? Vendor { get; set; }

        public long? ContactType { get; set; }

        public string? ContactPerson { get; set; }

        public string? ContactDesignation { get; set; }

        public string? Mobile { get; set; }

        public string? Email { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
