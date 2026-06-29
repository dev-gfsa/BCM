using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Main
{
    public class BcmAssetLocationDto //AssetLocation
    {
        public long? Id { get; set; }

        public long? BcmAssetId { get; set; }
        public long? BcmLocationId { get; set; }
        public bool? IsDeleted { get; set; } = false;

        public BcmAssetDto? BcmAsset { get; set; } = null;
        public BcmLocationDto? BcmLocation { get; set; } = null;
    }

    public class BcmAssetLocationAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long BcmAssetId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmLocationId { get; set; }
    }

    public class BcmAssetLocationEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmAssetId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmLocationId { get; set; }
    }
    public class BcmAssetLocationFilterDto
    {
        [CustomRequired("This is Required")]
        public long? BcmAssetId { get; set; } = null;
        public long? BcmLocationId { get; set; } = null;
    }
}
