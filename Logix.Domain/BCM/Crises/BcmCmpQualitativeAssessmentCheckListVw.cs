using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpQualitativeAssessmentCheckListVw
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? CrisesEventId { get; set; }
        public string? CriseEvent { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
