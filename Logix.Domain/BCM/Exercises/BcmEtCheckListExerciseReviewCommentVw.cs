using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmEtCheckListExerciseReviewCommentVw
    {
        public long Id { get; set; }
        public long? BcmEmpid { get; set; }
        public string? Name { get; set; }
        public string? Designation { get; set; }
        public long? BcmpositionId { get; set; }
        public string? Comment { get; set; }
        public string? Signatures { get; set; }
        public long? ChlistExerciseMethodId { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
