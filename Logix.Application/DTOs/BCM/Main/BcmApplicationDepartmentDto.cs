using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Main
{
    public class BcmApplicationDepartmentDto //ApplicationDepartment
    {
        public long? Id { get; set; }

        public long? BcmApplicationId { get; set; }
        public long? BcmDepartmentId { get; set; }
        public bool? IsDeleted { get; set; } = false;

        public BcmDepartmentDto? BcmDepartment { get; set; } = null;
        public BcmApplicationDto? BcmApplication { get; set; } = null;
    }

    public class BcmApplicationDepartmentAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long BcmApplicationId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDepartmentId { get; set; }
    }

    public class BcmApplicationDepartmentEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmApplicationId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDepartmentId { get; set; }
    }
    public class BcmApplicationDepartmentFilterDto
    {
        [CustomRequired("This is Required")]
        public long? BcmApplicationId { get; set; } = null;
        public long? BcmDepartmentId { get; set; } = null;
    }
}
