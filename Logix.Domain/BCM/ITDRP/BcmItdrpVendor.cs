using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.ITDRP
{
    [Table("BCM_ITDRP_Vendors")]
    public partial class BcmItdrpVendor
    {
        [Key]
        public long Id { get; set; }
        [Column("ITDRPlanId")]
        public long? ItdrplanId { get; set; }
        public long? VendorId { get; set; }
        public long? ExternalCommunicationChannelsId { get; set; }
        public long? CreateBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
