using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BCP
{
    public class BcmBcpPlanAuthorDto //BcpPlanAuthor
    {
        [CustomRequired("This is Required")]
        public long? Id { get; set; }
        public long? BcmBcpPlanId { get; set; }
        public long? BcmEmployeeId { get; set; }

        public bool? IsDeleted { get; set; }
        public BcmBcpPlanDto? BcmBcpPlan { get; set; }
        public BcmEmployeeDto? BcmEmployee { get; set; }
    }

    public class BcmBcpPlanAuthorAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmEmployeeId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBcpPlanId { get; set; }
    }

    public class BcmBcpPlanAuthorEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmEmployeeId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBcpPlanId { get; set; }
    }

    public class BcmBcpPlanAuthorFilterDto
    {
        public long? BcmBcpPlanId { get; set; } = null;
        public long? BcmEmployeeId { get; set; } = null;
    }
}
