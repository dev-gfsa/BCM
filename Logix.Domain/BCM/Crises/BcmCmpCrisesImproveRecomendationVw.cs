using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpCrisesImproveRecomendationVw
    {
        public long Id { get; set; }
        public string? Issue { get; set; }
        public string? Description { get; set; }
        public string? Recommendation { get; set; }
        public long? BcmCrisesEventId { get; set; }
        public string? CriseName { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
