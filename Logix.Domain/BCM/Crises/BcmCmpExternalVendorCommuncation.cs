using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_ExternalVendorCommuncations")]
    public partial class BcmCmpExternalVendorCommuncation
    {
        [Key]
        public long Id { get; set; }
        public long? VendorId { get; set; }
        public string? Name { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        public string? CommType { get; set; }
        public long? BcmCrisesEventId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
