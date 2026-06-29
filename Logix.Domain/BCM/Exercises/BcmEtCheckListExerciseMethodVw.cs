using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmEtCheckListExerciseMethodVw
    {
        public long Id { get; set; }
        public string? Details { get; set; }
        public string? Date { get; set; }
        public long? BcmLocationId { get; set; }
        public string? Location { get; set; }
        public long? BcmProcesseId { get; set; }
        [Column("Processes_Tested")]
        public string? ProcessesTested { get; set; }
        public long? ExerciseId { get; set; }
        public string? Exercises { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
