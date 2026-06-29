using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpCommandCenterPlandDto
    {

        [Key]
        public long Id { get; set; }
        public long? BcmCommandCenterId { get; set; }
        public long? PlanId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpCommandCenterPlandAddDto
    {

        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? BcmCommandCenterId { get; set; }

        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? PlanId { get; set; }

    }

    public class BcmCmpCommandCenterPlandEditDto
    {

        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("CommandCenterId rquierd")]
        [Range(1, Int64.MaxValue)]
        public long? BcmCommandCenterId { get; set; }

        [CustomRequired("pland Id requierd")]
        [Range(1, Int64.MaxValue)]
        public long? PlanId { get; set; }

    }

    public class BcmCmpCommandCenterPlandFilterDto
    {



        public long? BcmCommandCenterId { get; set; } = 0;
        public long? PlanId { get; set; } = 0;

    }
}
