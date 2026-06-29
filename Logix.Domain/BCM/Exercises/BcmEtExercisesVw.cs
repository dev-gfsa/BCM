using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmEtExercisesVw
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public long? TestTypeId { get; set; }
        public string? TestsTypeName { get; set; }
        [Column("description")]
        public string? Description { get; set; }
        public string? Objectives { get; set; }
        public string? Date { get; set; }
        public string? Duration { get; set; }
        public long? BcmLocationId { get; set; }
        public string? PrimarySite { get; set; }
        public long? Facilitator { get; set; }
        public string? Manager { get; set; }
        [Column("Days_Exercise_Start")]
        public string? DaysExerciseStart { get; set; }
        public string? Rate { get; set; }
        [Column("RTO")]
        public string? Rto { get; set; }
        [Column("RPO")]
        public string? Rpo { get; set; }
        public bool? IsDeleted { get; set; }
        public long? ExercisesStateId { get; set; }
        public string? Status { get; set; }
    }
}
