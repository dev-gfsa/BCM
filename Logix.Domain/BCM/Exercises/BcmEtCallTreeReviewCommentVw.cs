using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmEtCallTreeReviewCommentVw
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public long? BcmEmpid { get; set; }
        public string? Designation { get; set; }
        public long? BcmPositionId { get; set; }
        public string? Comment { get; set; }
        public string? Signatures { get; set; }
        public long? CallTreeExerciseMethodId { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
