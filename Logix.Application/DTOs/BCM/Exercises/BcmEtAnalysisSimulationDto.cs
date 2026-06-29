using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtAnalysisSimulationDto
    {

        public long Id { get; set; }
        public int? Activity { get; set; }
        public string? Result { get; set; }
        public long? SimTestMethodId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmEtAnalysisSimulationAddDto
    {

        [Required]
        public int? Activity { get; set; }
        [Required]
        public string? Result { get; set; } = null!;
        [Required, Range(1, Int64.MaxValue)]
        public long? SimTestMethodId { get; set; }

    }

    public class BcmEtAnalysisSimulationEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        public int? Activity { get; set; }
        [Required]
        public string? Result { get; set; } = null!;
        [Required, Range(1, Int64.MaxValue)]
        public long? SimTestMethodId { get; set; }
    }

    public class BcmEtAnalysisSimulationFilterDto
    {


        public int? Activity { get; set; } = 0;
        public string? Result { get; set; } = "";
        public long? SimTestMethodId { get; set; } = 0;

    }
}
