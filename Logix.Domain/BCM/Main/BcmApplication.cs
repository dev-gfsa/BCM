using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.ITDRP;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_Applications")]
    public partial class BcmApplication : BaseTraceEntity //Application 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Version { get; set; }
        public string? RTO { get; set; }
        public string? BusinessImpact { get; set; }
        public string? Comments { get; set; }

        //public long? ParentId { get; set; } //Dependencies
        //public long? BcmDepartmentId { get; set; } //Owner
        //public long? BcmContactId { get; set; }
        public long? BcmVendorId { get; set; }
        public long? BcmItdrpPlanId { get; set; }
        public long? TimeLineMTPDId { get; set; }
        public long? TimeLineRTOId { get; set; }
        public long? TimeLineRPOId { get; set; }
        public int? Priorty { get; set; }
        public int? PriortyGroup { get; set; }
        public int? StartTimeForRecovery { get; set; }
        public int? TimeRequiredforRecovery { get; set; }
        public int? SystemAvailabilityTime { get; set; }
        public string? BackupStrategy { get; set; }

        //public virtual BcmApplication? Parent { get; set; }
        //public virtual BcmDepartment? BcmDepartment { get; set; }
        //public virtual BcmContact? BcmContact { get; set; }
        public virtual BcmVendor? BcmVendor { get; set; }
        public virtual BcmLookupData? TimeLineMTPD { get; set; }
        public virtual BcmLookupData? TimeLineRTO { get; set; }
        public virtual BcmLookupData? TimeLineRPO { get; set; }
        public virtual BcmItdrpPlan? BcmItdrpPlan { get; set; }

    }
}
