using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BIA
{
    public class BcmBiaImpactPeriodDto //BiaImpactPeriod
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        //public long? BcmBiaPeriodImpactId { get; set; }
        public bool? IsDeleted { get; set; }
        //public BcmBiaPeriodImpactDto? BcmBiaPeriodImpact { get; set; }
    }

    public class BcmBiaImpactPeriodAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        //[CustomRequired("This is Required")]
        //[Range(1, Int64.MaxValue)]
        //public long? BcmBiaPeriodImpactId { get; set; }
    }

    public class BcmBiaImpactPeriodEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        //[CustomRequired("This is Required")]
        //[Range(1, Int64.MaxValue)]
        //public long? BcmBiaPeriodImpactId { get; set; }
    }

    public class BcmBiaImpactPeriodFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        //public long? BcmBiaPeriodImpactId { get; set; } = null;
    }
}
