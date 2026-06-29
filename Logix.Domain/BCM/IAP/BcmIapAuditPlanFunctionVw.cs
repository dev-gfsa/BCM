using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.IAP
{
    [Keyless]
    public partial class BcmIapAuditPlanFunctionVw
    {
        public long Id { get; set; }

        public long? FunctionId { get; set; }

        public string? FunName { get; set; }

        public string? FunDescription { get; set; }

        public string? Activity { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
