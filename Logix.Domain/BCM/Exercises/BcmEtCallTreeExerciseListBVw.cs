using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmEtCallTreeExerciseListBVw
    {

        public long Id { get; set; }
        public string? PersonContacted { get; set; }
        public long? BcmEmpId { get; set; }
        public string? ElapseTime { get; set; }
        public long? CallTreeExerciseMethodId { get; set; }
        [StringLength(8)]
        public string? StartTime { get; set; }
        [StringLength(8)]
        public string? EndTime { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
