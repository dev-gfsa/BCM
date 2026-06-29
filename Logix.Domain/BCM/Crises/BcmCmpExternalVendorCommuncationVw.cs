using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpExternalVendorCommuncationVw
    {
        public long Id { get; set; }
        public long? VendorId { get; set; }
        public string? Name { get; set; }
        public string? VendorName { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        public string? CommType { get; set; }
        public long? BcmCrisesEventId { get; set; }
        public string? CrisesName { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
