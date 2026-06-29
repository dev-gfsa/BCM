using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_VendorContact")]
    public partial class BcmBcpVendorContact
    {
        [Key]
        public long Id { get; set; }

        public long? VendorId { get; set; }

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
