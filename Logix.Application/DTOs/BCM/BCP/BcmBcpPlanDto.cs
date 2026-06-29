using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BCP
{
    public class BcmBcpPlanDto //BcpPlan
    {
        [CustomRequired("This is Required")]
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string? Overview { get; set; }
        public string? Scope { get; set; }
        public string? Policy { get; set; }
        public string? Objective { get; set; }
        public string? ApprovalDate { get; set; }
        public string? NextReviewDate { get; set; }
        public string? Template { get; set; }
        public long? BcmDepartmentId { get; set; }
        public long? BcmEmployeeId { get; set; }
        public long? ApprovalStateId { get; set; }
        public long? BCPLeadId { get; set; }

        public bool? IsDeleted { get; set; }
        public BcmDepartmentDto? BcmDepartment { get; set; }
        public BcmEmployeeDto? BcmEmployee { get; set; }
        public BcmLookupDataDto? ApprovalState { get; set; }
        public BcmEmployeeDto? BCPLead { get; set; }
    }

    public class BcmBcpPlanAddDto
    {
        public long? Id { get; private set; }
        public string? Name { get; set; }
        public string? Overview { get; set; }
        public string? Scope { get; set; }
        public string? Policy { get; set; }
        public string? Objective { get; set; }
        public string? ApprovalDate { get; set; }
        public string? NextReviewDate { get; set; }
        public string? Template { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? ApprovalStateId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BCPLeadId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmEmployeeId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDepartmentId { get; set; }
    }

    public class BcmBcpPlanEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Overview { get; set; }
        public string? Scope { get; set; }
        public string? Policy { get; set; }
        public string? Objective { get; set; }
        public string? ApprovalDate { get; set; }
        public string? NextReviewDate { get; set; }
        public string? Template { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? ApprovalStateId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BCPLeadId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmEmployeeId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDepartmentId { get; set; }
    }

    public class BcmBcpPlanFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Overview { get; set; } = string.Empty;
        public string? Scope { get; set; } = string.Empty;
        public string? Policy { get; set; } = string.Empty;
        public string? Objective { get; set; } = string.Empty;
        public string? ApprovalDate { get; set; } = string.Empty;
        public string? NextReviewDate { get; set; } = string.Empty;
        public string? Template { get; set; } = string.Empty;
        public long? ApprovalStateId { get; set; } = null;
        public long? BCPLeadId { get; set; } = null;
        public long? BcmDepartmentId { get; set; } = null;
        public long? BcmEmployeeId { get; set; } = null;
    }
}
