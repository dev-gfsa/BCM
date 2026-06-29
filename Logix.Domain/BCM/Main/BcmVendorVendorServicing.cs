using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_VendorVendorServicings")]
    public partial class BcmVendorVendorServicing : BaseTraceEntity //VendorVendorServicing
    {
        public long? BcmVendorId { get; set; } //Vendor
        public long? BcmVendorServicingId { get; set; } //VendorServicing

        public virtual BcmVendor? BcmVendor { get; set; }
        public virtual BcmVendorServicing? BcmVendorServicing { get; set; }
    }
}
