using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.OCP
{
    [Keyless]
    public partial class BcmCopOutsourcingproposalVw
    {
        public long Id { get; set; }

        public string? ProposalName { get; set; }
        public string? Description { get; set; }

        public long? DepartmentId { get; set; }

        public string? DepName { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
