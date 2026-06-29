using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtTableTopMethodDeficiencyDto
    {
        public long Id { get; set; }
        public string? DeficiencyObservedText { get; set; }
        public string? ActionProposed { get; set; }
        public long? TopTestMethodId { get; set; }


        public bool? IsDeleted { get; set; }
    }

    public class BcmEtTableTopMethodDeficiencyAddDto
    {
        [Required]
        public string? DeficiencyObservedText { get; set; } = null!;
        public string? ActionProposed { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? TopTestMethodId { get; set; }

    }

    public class BcmEtTableTopMethodDeficiencyEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        public string? DeficiencyObservedText { get; set; } = null!;
        public string? ActionProposed { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? TopTestMethodId { get; set; }

    }

    public class BcmEtTableTopMethodDeficiencyFilterDto
    {

        public string? DeficiencyObservedText { get; set; } = "";
        public string? ActionProposed { get; set; } = "";
        public long? TopTestMethodId { get; set; } = 0;

    }
}
