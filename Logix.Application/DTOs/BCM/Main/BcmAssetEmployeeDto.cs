using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Main
{
    public class BcmAssetEmployeeDto //AssetEmployee
    {
        public long? Id { get; set; }

        public long? BcmAssetId { get; set; }
        public long? BcmEmployeeId { get; set; }
        public bool? IsDeleted { get; set; } = false;

        public BcmAssetDto? BcmAsset { get; set; } = null;
        public BcmEmployeeDto? BcmEmployee { get; set; } = null;
    }

    public class BcmAssetEmployeeAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long BcmAssetId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmEmployeeId { get; set; }
    }

    public class BcmAssetEmployeeEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmAssetId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmEmployeeId { get; set; }
    }
    public class BcmAssetEmployeeFilterDto
    {
        [CustomRequired("This is Required")]
        public long? BcmAssetId { get; set; } = null;
        public long? BcmEmployeeId { get; set; } = null;
    }
}
