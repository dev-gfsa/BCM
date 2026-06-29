using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtSimulationTestMethodDto
    {


        public long Id { get; set; }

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

    public class BcmEtSimulationTestMethodAddDto
    {

        [Required]

        public string? ScenarioDescription { get; set; } = null!;
        [Required]
        public string? DateofTest { get; set; } = null!;
        [Required, Range(0, Int64.MaxValue)]
        public long? BcmLocation { get; set; }
        [Required, Range(0, Int64.MaxValue)]
        public long? BcmProcessesTested { get; set; }
        [Required]
        public string? ServicesImpacted { get; set; } = null!;
        [Required, Range(0, Int64.MaxValue)]
        public long? ExerciseId { get; set; }
    }

    public class BcmEtSimulationTestMethodEditDto
    {
        [Required, Range(0, Int64.MaxValue)]
        public long Id { get; set; }

        [Required]

        public string? ScenarioDescription { get; set; } = null!;
        [Required]
        public string? DateofTest { get; set; } = null!;
        [Required, Range(0, Int64.MaxValue)]
        public long? BcmLocation { get; set; }
        [Required, Range(0, Int64.MaxValue)]
        public long? BcmProcessesTested { get; set; }
        [Required]
        public string? ServicesImpacted { get; set; } = null!;
        [Required, Range(0, Int64.MaxValue)]
        public long? ExerciseId { get; set; }
    }

    public class BcmEtSimulationTestMethodFilterDto
    {



        public string? ScenarioDescription { get; set; } = "";
        public string? DateofTest { get; set; } = "";
        public long? BcmLocation { get; set; } = 0;
        public long? BcmProcessesTested { get; set; } = 0;
        public string? ServicesImpacted { get; set; } = "";
        public long? ExerciseId { get; set; } = 0;
    }
}

