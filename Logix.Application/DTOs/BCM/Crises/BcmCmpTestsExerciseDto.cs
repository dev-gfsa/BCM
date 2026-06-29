using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpTestsExerciseDto
    {

        public long Id { get; set; }
        public long? BcmEtExerciseId { get; set; }
        public long? BcmCmpPlanId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpTestsExerciseAddDto
    {
        public long? Id { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? BcmEtExerciseId { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? BcmCmpPlanId { get; set; }

    }
    public class BcmCmpTestsExerciseEditDto
    {
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? BcmEtExerciseId { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? BcmCmpPlanId { get; set; }

    }
    public class BcmCmpTestsExerciseFilterDto
    {

        public long? BcmEtExerciseId { get; set; } = 0;
        public long? BcmCmpPlanId { get; set; } = 0;

    }
}
