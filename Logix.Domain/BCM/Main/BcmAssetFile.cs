using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_AssetFiles")]
    public partial class BcmAssetFile : BaseTraceEntity //AssetFile
    {
        public string? FileName { get; set; } //FileName
        public string? FilePath { get; set; } //FilePath
        public long? BcmAssetId { get; set; } //Asset

        public virtual BcmAsset? BcmAsset { get; set; }
    }
}
