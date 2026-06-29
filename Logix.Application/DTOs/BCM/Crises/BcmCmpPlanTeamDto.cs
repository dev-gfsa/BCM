using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpPlanTeamDto
    {

        public long Id { get; set; }
        public long? BcmTemId { get; set; }
        public long? BcmCmpPlanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpPlanTeamAddDto
    {

        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? BcmTemId { get; set; }

        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? BcmCmpPlanId { get; set; }

    }

    public class BcmCmpPlanTeamEditDto
    {
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? BcmTemId { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? BcmCmpPlanId { get; set; }

    }



    public class BcmCmpPlanTeamFilterDto
    {


        public long? BcmTemId { get; set; } = 0;
        public long? BcmCmpPlanId { get; set; } = 0;

    }






}
