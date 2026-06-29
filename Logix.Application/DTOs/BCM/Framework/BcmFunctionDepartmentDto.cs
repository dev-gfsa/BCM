using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmFunctionDepartmentDto //FunctionDepartment
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public long? BcmDepartmentId { get; set; }
        public long? BcmFunctionId { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmDepartmentDto? BcmDepartment { get; set; } = null;
        public BcmFunctionDto? BcmFunction { get; set; } = null;

    }

    public class BcmFunctionDepartmentAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDepartmentId { get; set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmFunctionId { get; set; }
    }

    public class BcmFunctionDepartmentEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDepartmentId { get; set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmFunctionId { get; set; }
    }

    public class BcmFunctionDepartmentFilterDto
    {
        public long? BcmDepartmentId { get; set; } = null;
        public long? BcmFunctionId { get; set; } = null;

    }
}
