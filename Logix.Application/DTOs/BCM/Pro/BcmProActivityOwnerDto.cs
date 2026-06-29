using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Pro
{
    public class BcmProActivityOwnerDto //ProActivityOwner
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public long? BcmProActivityId { get; set; }
        public long? BcmDepartmentId { get; set; }
        public long? BcmFunctionId { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmProActivityDto? BcmProActivity { get; set; } = null;
        public BcmDepartmentDto? BcmDepartment { get; set; } = null;
        public BcmFunctionDto? BcmFunction { get; set; } = null;

    }

    public class BcmProActivityOwnerAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        [Range(1, long.MaxValue)]
        public long? BcmProActivityId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, long.MaxValue)]
        public long? BcmDepartmentId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, long.MaxValue)]
        public long? BcmFunctionId { get; set; }
    }

    public class BcmProActivityOwnerEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, long.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, long.MaxValue)]
        public long? BcmProActivityId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, long.MaxValue)]
        public long? BcmDepartmentId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, long.MaxValue)]
        public long? BcmFunctionId { get; set; }
    }

    public class BcmProActivityOwnerFilterDto
    {
        public long? BcmProActivityId { get; set; } = null;
        public long? BcmDepartmentId { get; set; } = null;
        public long? BcmFunctionId { get; set; } = null;

    }
}
