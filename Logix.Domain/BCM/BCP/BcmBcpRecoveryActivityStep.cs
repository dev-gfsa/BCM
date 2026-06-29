using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Framework;
using Logix.Domain.BCM.Main;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_RecoveryActivitySteps")]
    public partial class BcmBcpRecoveryActivityStep : BaseTraceEntity //BcmBcp 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? TimeFrame { get; set; }
        [Range(1, 100, ErrorMessage = "Status must be between 1 and 100.")]
        public int? Status { get; set; }
        public string? MetricForSuccess { get; set; }
        public string? ResourceRequired { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }

        public long? BcmVendorId { get; set; } //BcmVendor
        public long? BcmEmployeeId { get; set; } //BcmEmployee
        public long? BcmBcpRecoveryActivityId { get; set; } //BcmBcpRecoveryActivity

        public virtual BcmVendor? BcmVendor { get; set; }
        public virtual BcmEmployee? BcmEmployee { get; set; }
        public virtual BcmBcpRecoveryActivity? BcmBcpRecoveryActivity { get; set; }
    }
}
