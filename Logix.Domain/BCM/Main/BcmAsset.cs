using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_Assets")]
    public partial class BcmAsset : BaseTraceEntity //BcmAsset 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }

        public long? BcmVendorId { get; set; }
        public virtual BcmVendor? BcmVendor { get; set; }

    }
}
