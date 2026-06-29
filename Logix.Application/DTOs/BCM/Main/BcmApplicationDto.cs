using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.ITDRP;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Main
{
    public class BcmApplicationDto //Application
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Version { get; set; }
        public string? RTO { get; set; }
        public string? BusinessImpact { get; set; }
        public string? Comments { get; set; }

        //public long? ParentId { get; set; }
        //public long? BcmDepartmentId { get; set; }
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

        public bool? IsDeleted { get; set; } = false;
        //public BcmApplicationDto? Parent { get; set; } = null;
        //public BcmDepartmentDto? BcmDepartment { get; set; } = null;
        //public BcmContactDto? BcmContact { get; set; } = null;
        public BcmVendorDto? BcmVendor { get; set; } = null;
        public BcmLookupDataDto? TimeLineMTPD { get; set; } = null;
        public BcmLookupDataDto? TimeLineRTO { get; set; } = null;
        public BcmLookupDataDto? TimeLineRPO { get; set; } = null;
        public BcmItdrpPlanDto? BcmItdrpPlan { get; set; } = null;
    }

    public class BcmApplicationAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Version { get; set; }
        public string? RTO { get; set; }
        public string? BusinessImpact { get; set; }
        public string? Comments { get; set; }

        //public long? ParentId { get; set; }
        //public long? BcmDepartmentId { get; set; }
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
    }

    public class BcmApplicationEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Version { get; set; }
        public string? RTO { get; set; }
        public string? BusinessImpact { get; set; }
        public string? Comments { get; set; }

        //public long? ParentId { get; set; }
        //public long? BcmDepartmentId { get; set; }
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
    }
    public class BcmApplicationFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string? Version { get; set; } = string.Empty;
        public string? RTO { get; set; } = string.Empty;
        public string? BusinessImpact { get; set; } = string.Empty;
        public string? Comments { get; set; } = string.Empty;
        //public long? ParentId { get; set; } = null;
        //public long? BcmDepartmentId { get; set; } = null;
        //public long? BcmContactId { get; set; } = null;
        public long? BcmVendorId { get; set; } = null;
        public long? BcmItdrpPlanId { get; set; } = null;
        public long? TimeLineMTPDId { get; set; } = null;
        public long? TimeLineRTOId { get; set; } = null;
        public long? TimeLineRPOId { get; set; } = null;
        public int? Priorty { get; set; } = null;
        public int? PriortyGroup { get; set; } = null;
        public int? StartTimeForRecovery { get; set; } = null;
        public int? TimeRequiredforRecovery { get; set; } = null;
        public int? SystemAvailabilityTime { get; set; } = null;
        public string? BackupStrategy { get; set; } = string.Empty;
    }
}
