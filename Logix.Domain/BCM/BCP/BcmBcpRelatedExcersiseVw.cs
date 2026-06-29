using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCP
{
    [Keyless]
    public partial class BcmBcpRelatedExcersiseVw
    {
        public long Id { get; set; }

        public long ExercisesPlanid { get; set; }

        public string? Name { get; set; }

        public long? PlanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
