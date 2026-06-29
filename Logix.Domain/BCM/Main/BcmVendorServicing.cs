using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_VendorServicings")]
    public partial class BcmVendorServicing : BaseTraceEntity //BcmVendorServicing 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }

    }
}
