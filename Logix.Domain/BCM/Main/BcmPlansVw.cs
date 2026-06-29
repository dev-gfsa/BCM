using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Main
{
    [Keyless]
    public partial class BcmPlansVw
    {
        public long Id { get; set; }

        public string? PlanName { get; set; }

        public string? PlanDescription { get; set; }

        public long? PlanTypeId { get; set; }

        public bool? IsDeleted { get; set; }

        public string? PlansTypesName { get; set; }

        public string? PlansTypesDescription { get; set; }
    }

}
