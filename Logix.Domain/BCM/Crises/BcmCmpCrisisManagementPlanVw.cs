using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpCrisisManagementPlanVw
    {
        public long Id { get; set; }
        [StringLength(250)]
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }
        public string? Crise { get; set; }
        public long? CrisesEventId { get; set; }
    }
}
