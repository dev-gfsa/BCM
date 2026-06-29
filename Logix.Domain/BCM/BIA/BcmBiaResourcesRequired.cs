using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Framework;
using Logix.Domain.BCM.Main;

namespace Logix.Domain.BCM.BIA
{
    [Table("BCM_BIA_ResourcesRequireds")]
    public partial class BcmBiaResourcesRequired : BaseTraceEntity //BiaResourcesRequired 
    {
        public string? Name { get; set; } //While
        public string? Description { get; set; }
        public string? Normal { get; set; }
        public string? Other { get; set; }

        public long? BcmBiaAssessmentId { get; set; } //BcmBiaAssessment
        public long? BcmApplicationId { get; set; } //BcmApplication
        public long? BcmLocationId { get; set; } //BcmLocation
        public long? BcmEmployeeId { get; set; } //BcmEmployee
        public long? BcmPositionId { get; set; } //BcmPosition
        public long? BcmVendorId { get; set; } //BcmVendor
        public long? BcmAssetId { get; set; } //BcmAsset

        public virtual BcmBiaAssessment? BcmBiaAssessment { get; set; }
        public virtual BcmApplication? BcmApplication { get; set; }
        public virtual BcmLocation? BcmLocation { get; set; }
        public virtual BcmEmployee? BcmEmployee { get; set; }
        public virtual BcmPosition? BcmPosition { get; set; }
        public virtual BcmVendor? BcmVendor { get; set; }
        public virtual BcmAsset? BcmAsset { get; set; }
    }
}
