using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmEmployeeDto //Employee
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string? Address { get; set; }
        public long? BcmDepartmentId { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmDepartmentDto? BcmDepartment { get; set; } = null;
    }

    public class BcmEmployeeAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string? Address { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDepartmentId { get; set; }
    }

    public class BcmEmployeeEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string? Address { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDepartmentId { get; set; }
    }

    public class BcmEmployeeFilterDto
    {
        public long? Id { get; set; } = null;
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public string? Mobile { get; set; } = string.Empty;
        public string? Address { get; set; } = string.Empty;
        public long? BcmDepartmentId { get; set; } = null;
    }
}
