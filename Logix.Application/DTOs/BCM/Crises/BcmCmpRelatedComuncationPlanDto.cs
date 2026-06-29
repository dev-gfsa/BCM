using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpRelatedComuncationPlanDto
    {
        [Key]
        public long Id { get; set; }
        public long? BcmRelatedPlanId { get; set; }
        public long? BcmPlanId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpRelatedComuncationPlanAddDto
    {
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? BcmRelatedPlanId { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? BcmPlanId { get; set; }

    }

    public class BcmCmpRelatedComuncationPlanEditDto
    {
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? BcmRelatedPlanId { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? BcmPlanId { get; set; }

    }

    public class BcmCmpRelatedComuncationPlanFilterDto
    {


        public long? BcmRelatedPlanId { get; set; } = 0;
        public long? BcmPlanId { get; set; } = 0;

    }
}
