using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.CDI
{
    [Keyless]
    public partial class BcmCdiReviewingAuthorityVw
    {
        public long Id { get; set; }

        public long? EmpId { get; set; }

        public string? EmpName { get; set; }

        public string? EmpEmail { get; set; }

        public string? EmpMobile { get; set; }

        public string? EmpAddress { get; set; }

        public long? MasterDocId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
