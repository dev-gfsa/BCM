using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_ImpcatedVendorsByEvent")]
    public partial class BcmCmpImpcatedVendorsByEvent
    {
        [Key]
        public long Id { get; set; }
        public long? VendorId { get; set; }
        public string? Description { get; set; }
        public long? CrisesEventId { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
