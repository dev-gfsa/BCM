using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{
    [Keyless]
    public partial class BcmFrpRecoverPlanVw
    {
        public long Id { get; set; }

        [Unicode(false)]
        public string? PlanName { get; set; }

        [Unicode(false)]
        public string? Purpose { get; set; }

        public string? Description { get; set; }

        public long? ProcessActivityid { get; set; }

        public string? ProName { get; set; }

        public long? NormalConditionApplied { get; set; }

        public string? NormalName { get; set; }

        public long? DisruptiveConditionsApplied { get; set; }

        public string? DisruptiveName { get; set; }

        public long? DesignationPersonId { get; set; }

        public string? EmpName { get; set; }

        public string? EmpEmail { get; set; }

        public string? EmpMobile { get; set; }

        public string? EmpAddress { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
