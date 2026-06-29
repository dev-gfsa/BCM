using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmEtTableTopMethodDeficiencieVw
    {
        public long Id { get; set; }
        public string? DeficiencyObservedText { get; set; }
        public string? ActionProposed { get; set; }
        public long? TopTestMethodId { get; set; }
        public string? FunctionTested { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
