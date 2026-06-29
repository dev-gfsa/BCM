using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmEtTableTopTestMethodVw
    {
        public long Id { get; set; }
        public string? FunctionTested { get; set; }
        public string? DateofTest { get; set; }
        public long? BcmLocationId { get; set; }
        [Column("Location_Name")]
        public string? LocationName { get; set; }
        public long? ProcessesTested { get; set; }
        [Column("Processe_Name")]
        public string? ProcesseName { get; set; }
        public long? ExerciseId { get; set; }
        [Column("Exercise_Name")]
        public string? ExerciseName { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
