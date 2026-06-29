using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Framework;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_AssetEmployees")]
    public partial class BcmAssetEmployee : BaseTraceEntity //AssetEmployee
    {
        public long? BcmAssetId { get; set; } //Asset
        public long? BcmEmployeeId { get; set; } //Employee

        public virtual BcmAsset? BcmAsset { get; set; }
        public virtual BcmEmployee? BcmEmployee { get; set; }
    }
}
