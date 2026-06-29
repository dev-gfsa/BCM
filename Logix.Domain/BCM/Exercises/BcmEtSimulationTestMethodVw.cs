using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmEtSimulationTestMethodVw
    {
        public long Id { get; set; }
        [Column("Scenario_Description")]
        public string? ScenarioDescription { get; set; }
        public string? DateofTest { get; set; }
        public long? BcmLocation { get; set; }
        [Column("Location_Name")]
        public string? LocationName { get; set; }
        public long? BcmProcessesTested { get; set; }
        [Column("Processes_Name")]
        public string? ProcessesName { get; set; }
        public string? ServicesImpacted { get; set; }
        public long? ExerciseId { get; set; }
        [Column("Exercise_Name")]
        public string? ExerciseName { get; set; }
        public long CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
