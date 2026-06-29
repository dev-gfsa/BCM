using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpBcmCmpCasueVw
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? CrisisClassification { get; set; }
        public bool? IsDeleted { get; set; }
        public long? BcmCmpCriseTypeId { get; set; }
    }
}
