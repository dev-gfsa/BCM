using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Risk
{
    [Keyless]
    public partial class BcmRiskRelatedProcessVw
    {
        public long Id { get; set; }

        public long? Processid { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public long? Risksid { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
