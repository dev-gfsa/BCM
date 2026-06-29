using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Exercises
{
    [Table("BCM_ET_Simulation_TestMethods")]
    public partial class BcmEtSimulationTestMethod
    {
        [Key]
        public long Id { get; set; }
        [Column("Scenario_Description")]
        public string? ScenarioDescription { get; set; }
        public string? DateofTest { get; set; }
        public long? BcmLocation { get; set; }
        public long? BcmProcessesTested { get; set; }
        public string? ServicesImpacted { get; set; }
        public long? ExerciseId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
