using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_AssetLocations")]
    public partial class BcmAssetLocation : BaseTraceEntity //AssetLocation
    {
        public long? BcmAssetId { get; set; } //Asset
        public long? BcmLocationId { get; set; } //Location

        public virtual BcmAsset? BcmAsset { get; set; }
        public virtual BcmLocation? BcmLocation { get; set; }
    }
}
