using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmDepartmentDto //Department
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? ParentId { get; set; }
        public long? BcmLocationId { get; set; }
        public bool? IsDeleted { get; set; }
        public BcmDepartmentDto? Parent { get; set; }
        public BcmLocationDto? BcmLocation { get; set; }
    }

    public class BcmDepartmentAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmLocationId { get; set; }
        public long? ParentId { get; set; }
    }

    public class BcmDepartmentEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmLocationId { get; set; }
        public long? ParentId { get; set; }
    }

    public class BcmDepartmentFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public long? ParentId { get; set; } = null;
        public long? BcmLocationId { get; set; } = null;
    }
}
