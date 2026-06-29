using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Pro
{
    public class BcmProActivityPersonsInvolveDto //ProActivityPersonsInvolve
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public long? BcmProActivityId { get; set; }
        public long? BcmEmployeeId { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmProActivityDto? BcmProActivity { get; set; } = null;
        public BcmEmployeeDto? BcmEmployee { get; set; } = null;

    }

    public class BcmProActivityPersonsInvolveAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        [Range(1, long.MaxValue)]
        public long? BcmProActivityId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, long.MaxValue)]
        public long? BcmEmployeeId { get; set; }
    }

    public class BcmProActivityPersonsInvolveEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, long.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, long.MaxValue)]
        public long? BcmProActivityId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, long.MaxValue)]
        public long? BcmEmployeeId { get; set; }
    }

    public class BcmProActivityPersonsInvolveFilterDto
    {
        public long? BcmProActivityId { get; set; } = null;
        public long? BcmEmployeeId { get; set; } = null;

    }
}
