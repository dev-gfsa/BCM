using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Main
{
    public class BcmAssetDto //BcmAsset
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        public long? BcmVendorId { get; set; }
        public bool? IsDeleted { get; set; } = false;
        public BcmVendorDto? BcmVendor { get; set; } = null;
    }

    public class BcmAssetAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? BcmVendorId { get; set; }
    }

    public class BcmAssetEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? BcmVendorId { get; set; }

    }
    public class BcmAssetFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public long? BcmVendorId { get; set; } = null;
    }
}
