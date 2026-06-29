using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCA
{
    [Keyless]
    public partial class BcmBcaImprovementActionPlanReviewersVw
    {
        public long Id { get; set; }

        public long? ImprovementActionPlanId { get; set; }

        public long? ReviewerId { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ReviewDate { get; set; }

        public string? RevieweSign { get; set; }

        public bool? IsDeleted { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Email { get; set; }

        public string? Mobile { get; set; }

        public string? Address { get; set; }
    }
}
