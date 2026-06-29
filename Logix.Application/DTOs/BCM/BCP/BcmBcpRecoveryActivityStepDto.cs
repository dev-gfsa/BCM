using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BCP
{
    public class BcmBcpRecoveryActivityStepDto //BcpRecoveryActivityStep
    {
        [CustomRequired("This is Required")]
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? TimeFrame { get; set; }
        [Range(1, 100, ErrorMessage = "Status must be between 1 and 100.")]
        public int? Status { get; set; }
        public string? MetricForSuccess { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public string? ResourceRequired { get; set; }
        public long? BcmVendorId { get; set; }
        public long? BcmBcpRecoveryActivityId { get; set; }
        public long? BcmEmployeeId { get; set; }

        public bool? IsDeleted { get; set; }
        public BcmVendorDto? BcmVendor { get; set; }
        public BcmBcpRecoveryActivityDto? BcmBcpRecoveryActivity { get; set; }
        public BcmBcpRecoveryActivityDto? BcmEmployee { get; set; }
    }

    public class BcmBcpRecoveryActivityStepAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? TimeFrame { get; set; }
        [Range(1, 100, ErrorMessage = "Status must be between 1 and 100.")]
        public int? Status { get; set; }
        public string? MetricForSuccess { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public string? ResourceRequired { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmEmployeeId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBcpRecoveryActivityId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmVendorId { get; set; }
    }

    public class BcmBcpRecoveryActivityStepEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? TimeFrame { get; set; }
        [Range(1, 100, ErrorMessage = "Status must be between 1 and 100.")]
        public int? Status { get; set; }
        public string? MetricForSuccess { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public string? ResourceRequired { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmEmployeeId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBcpRecoveryActivityId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmVendorId { get; set; }
    }

    public class BcmBcpRecoveryActivityStepFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string? TimeFrame { get; set; } = string.Empty;
        public string? MetricForSuccess { get; set; } = string.Empty;
        public string? StartDate { get; set; } = string.Empty;
        public string? EndDate { get; set; } = string.Empty;
        public string? ResourceRequired { get; set; } = string.Empty;
        [Range(1, 100, ErrorMessage = "Status must be between 1 and 100.")]
        public int? Status { get; set; }
        public long? BcmEmployeeId { get; set; } = null;
        public long? BcmVendorId { get; set; } = null;
        public long? BcmBcpRecoveryActivityId { get; set; } = null;
    }
}
