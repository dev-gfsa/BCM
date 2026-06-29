using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Pro;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Main
{
    public class BcmApplicationProActivityDto //ApplicationProActivity
    {
        public long? Id { get; set; }

        public long? BcmApplicationId { get; set; }
        public long? BcmProActivityId { get; set; }
        public bool? IsDeleted { get; set; } = false;

        public BcmProActivityDto? BcmProActivity { get; set; } = null;
        public BcmApplicationDto? BcmApplication { get; set; } = null;
    }

    public class BcmApplicationProActivityAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long BcmApplicationId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmProActivityId { get; set; }
    }

    public class BcmApplicationProActivityEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmApplicationId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmProActivityId { get; set; }
    }
    public class BcmApplicationProActivityFilterDto
    {
        [CustomRequired("This is Required")]
        public long? BcmApplicationId { get; set; } = null;
        public long? BcmProActivityId { get; set; } = null;
    }
}
