using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.CR
{


    public class BcmCrThreatsPlanDto
    {

        public long Id { get; set; }

        public long CrplanId { get; set; }

        public long ThreatId { get; set; }
        public bool IsDeleted { get; set; }


    }


    public class BcmCrThreatsPlanAddDto
    {

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long CrplanId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long ThreatId { get; set; }
    }


    public class BcmCrThreatsPlanEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long CrplanId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long ThreatId { get; set; }
    }

    public class BcmCrThreatsPlanFilterDto
    {

        public long CrplanId { get; set; } = 0;

        public long ThreatId { get; set; } = 0;
    }

}
