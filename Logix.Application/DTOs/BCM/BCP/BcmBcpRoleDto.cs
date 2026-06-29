using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BCP
{
    public class BcmBcpRoleDto //BcpRole
    {
        [CustomRequired("This is Required")]
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string? Responsibilities { get; set; }

        public long? BcmBcpPlanId { get; set; }
        public long? BcmEmployeeId { get; set; }
        public long? AlternativeId { get; set; }

        public bool? IsDeleted { get; set; }
        public BcmBcpPlanDto? BcmBcpPlan { get; set; }
        public BcmEmployeeDto? BcmEmployee { get; set; }
        public BcmEmployeeDto? Alternative { get; set; }
    }

    public class BcmBcpRoleAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Responsibilities { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? AlternativeId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmEmployeeId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBcpPlanId { get; set; }
    }

    public class BcmBcpRoleEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Responsibilities { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? AlternativeId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmEmployeeId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBcpPlanId { get; set; }
    }

    public class BcmBcpRoleFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Responsibilities { get; set; } = string.Empty;
        public long? AlternativeId { get; set; } = null;
        public long? BcmBcpPlanId { get; set; } = null;
        public long? BcmEmployeeId { get; set; } = null;
    }
}
