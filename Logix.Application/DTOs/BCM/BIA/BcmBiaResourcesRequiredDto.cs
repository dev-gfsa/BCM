using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BIA
{
    public class BcmBiaResourcesRequiredDto //BiaResourcesRequired
    {
        [CustomRequired("This is Required")]
        public long? Id { get; set; }
        public string? Name { get; set; } //While
        public string? Description { get; set; }
        public string? Normal { get; set; }
        public string? Other { get; set; }

        public long? BcmBiaAssessmentId { get; set; }
        public long? BcmApplicationId { get; set; }
        public long? BcmLocationId { get; set; }
        public long? BcmEmployeeId { get; set; }
        public long? BcmPositionId { get; set; }
        public long? BcmVendorId { get; set; }
        public long? BcmAssetId { get; set; }

        public bool? IsDeleted { get; set; }
        public BcmBiaAssessmentDto? BcmBiaAssessment { get; set; }
        public BcmApplicationDto? BcmApplication { get; set; }
        public BcmLocationDto? BcmLocation { get; set; }
        public BcmVendorDto? BcmVendor { get; set; }
        public BcmEmployeeDto? BcmEmployee { get; set; }
        public BcmPositionDto? BcmPosition { get; set; }
        public BcmAssetDto? BcmAsset { get; set; }
    }

    public class BcmBiaResourcesRequiredAddDto
    {
        public long? Id { get; private set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Normal { get; set; }
        public string? Other { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }

        public long? BcmApplicationId { get; set; }
        public long? BcmLocationId { get; set; }
        public long? BcmEmployeeId { get; set; }
        public long? BcmPositionId { get; set; }
        public long? BcmVendorId { get; set; }
        public long? BcmAssetId { get; set; }
    }

    public class BcmBiaResourcesRequiredEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Normal { get; set; }
        public string? Other { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }

        public long? BcmApplicationId { get; set; }
        public long? BcmLocationId { get; set; }
        public long? BcmEmployeeId { get; set; }
        public long? BcmPositionId { get; set; }
        public long? BcmVendorId { get; set; }
        public long? BcmAssetId { get; set; }
    }

    public class BcmBiaResourcesRequiredFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string? Normal { get; set; } = string.Empty;
        public string? Other { get; set; } = string.Empty;
        public long? BcmBiaAssessmentId { get; set; } = null;
        public long? BcmApplicationId { get; set; } = null;
        public long? BcmLocationId { get; set; } = null;
        public long? BcmEmployeeId { get; set; } = null;
        public long? BcmPositionId { get; set; } = null;
        public long? BcmVendorId { get; set; } = null;
        public long? BcmAssetId { get; set; } = null;
    }
}
