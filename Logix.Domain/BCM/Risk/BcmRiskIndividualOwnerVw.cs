using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Risk
{
    [Keyless]
    public partial class BcmRiskIndividualOwnerVw
    {
        public long Id { get; set; }

        public long? EmpId { get; set; }

        public string? EmName { get; set; }

        public string? EmDescription { get; set; }

        public string? EmEmail { get; set; }

        public string? EmMobile { get; set; }

        public string? EmAddress { get; set; }

        public long? Risksid { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
