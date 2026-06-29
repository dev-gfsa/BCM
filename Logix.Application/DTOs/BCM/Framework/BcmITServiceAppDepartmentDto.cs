using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmITServiceAppDepartmentDto //ITServiceAppDepartment
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public long? BcmDepartmentId { get; set; }
        public long? BcmITServiceAppId { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmDepartmentDto? BcmDepartment { get; set; } = null;
        public BcmITServiceAppDto? BcmITServiceApp { get; set; } = null;

    }

    public class BcmITServiceAppDepartmentAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDepartmentId { get; set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmITServiceAppId { get; set; }
    }

    public class BcmITServiceAppDepartmentEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDepartmentId { get; set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmITServiceAppId { get; set; }
    }

    public class BcmITServiceAppDepartmentFilterDto
    {
        public long? BcmDepartmentId { get; set; } = null;
        public long? BcmITServiceAppId { get; set; } = null;

    }
}
