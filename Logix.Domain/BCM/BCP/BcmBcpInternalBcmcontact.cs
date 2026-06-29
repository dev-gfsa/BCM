using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_InternalBCMContact")]
    public partial class BcmBcpInternalBcmcontact
    {
        [Key]
        public long Id { get; set; }

        [Column("empid")]
        public long? Empid { get; set; }

        public string? Remark { get; set; }

        public long? PlanId { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
