using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.ITDRP
{
    public class BcmItdrpPlanRelatedCriseEventDto
    {
        public long Id { get; set; }

        public long? BcmItdrpPlanId { get; set; }

        public long? BcmCmpCriseEventId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmItdrpPlanRelatedCriseEventAddDto
    {

        public long? Id { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmItdrpPlanId { get; set; }

        [Required, Range(1, Int64.MaxValue)]
        public long? BcmCmpCriseEventId { get; set; }


    }

    public class BcmItdrpPlanRelatedCriseEventEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmItdrpPlanId { get; set; }

        [Required, Range(1, Int64.MaxValue)]
        public long? BcmCmpCriseEventId { get; set; }


    }

    public class BcmItdrpPlanRelatedCriseEventFilterDto
    {



        public long? BcmItdrpPlanId { get; set; } = 0;


        public long? BcmCmpCriseEventId { get; set; } = 0;


    }


}
