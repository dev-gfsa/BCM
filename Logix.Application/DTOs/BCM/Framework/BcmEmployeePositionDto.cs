using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmEmployeePositionDto //EmployeePosition
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public long? BcmPositionId { get; set; }
        public long? BcmPreviousPositionId { get; set; }
        public long? BcmEmployeeId { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmPositionDto? BcmPosition { get; set; } = null;
        public BcmPositionDto? BcmPreviousPosition { get; set; } = null;
        public BcmEmployeeDto? BcmEmployee { get; set; } = null;

    }

    public class BcmEmployeePositionAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmPositionId { get; set; }
        public long? BcmPreviousPositionId { get; set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmEmployeeId { get; set; }
    }

    public class BcmEmployeePositionEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmPositionId { get; set; }
        public long? BcmPreviousPositionId { get; set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmEmployeeId { get; set; }
    }

    public class BcmEmployeePositionFilterDto
    {
        public long? BcmPositionId { get; set; } = null;
        public long? BcmPreviousPositionId { get; set; } = null;
        public long? BcmEmployeeId { get; set; } = null;

    }
}
