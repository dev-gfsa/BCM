using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BCP
{
    public class BcmBcpPlanLocationDto //BcpPlanLocation
    {
        [CustomRequired("This is Required")]
        public long? Id { get; set; }
        public long? BcmBcpPlanId { get; set; }
        public long? BcmLocationId { get; set; }
        public long? LocationTypeId { get; set; }

        public bool? IsDeleted { get; set; }
        public BcmLookupDataDto? LocationType { get; set; }
        public BcmBcpPlanDto? BcmBcpPlan { get; set; }
        public BcmLocationDto? BcmLocation { get; set; }
    }

    public class BcmBcpPlanLocationAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmLocationId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBcpPlanId { get; set; }
        public long? LocationTypeId { get; set; }
    }

    public class BcmBcpPlanLocationEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmLocationId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBcpPlanId { get; set; }
        public long? LocationTypeId { get; set; }
    }

    public class BcmBcpPlanLocationFilterDto
    {
        public long? BcmBcpPlanId { get; set; } = null;
        public long? BcmLocationId { get; set; } = null;
        public long? LocationTypeId { get; set; } = null;
    }
}
