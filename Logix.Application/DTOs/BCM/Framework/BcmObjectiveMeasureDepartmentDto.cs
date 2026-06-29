using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmObjectiveMeasureDepartmentDto //ObjectiveMeasureDepartment
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public long? BcmDepartmentId { get; set; }
        public long? BcmObjectiveMeasureId { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmDepartmentDto? BcmDepartment { get; set; } = null;
        public BcmObjectiveMeasureDto? BcmObjectiveMeasure { get; set; } = null;

    }

    public class BcmObjectiveMeasureDepartmentAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDepartmentId { get; set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmObjectiveMeasureId { get; set; }
    }

    public class BcmObjectiveMeasureDepartmentEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDepartmentId { get; set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmObjectiveMeasureId { get; set; }
    }

    public class BcmObjectiveMeasureDepartmentFilterDto
    {
        public long? BcmDepartmentId { get; set; } = null;
        public long? BcmObjectiveMeasureId { get; set; } = null;

    }
}
