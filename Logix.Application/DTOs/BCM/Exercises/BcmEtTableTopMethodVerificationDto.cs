using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtTableTopMethodVerificationDto
    {
        public long Id { get; set; }
        public string? ProposedAction { get; set; }
        public long? Responsibility { get; set; }
        public string? ClosureDate { get; set; }
        public long? ExercisesState { get; set; }
        public long? TopTestMethodId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmEtTableTopMethodVerificationAddDto
    {
        [Required]
        public string? ProposedAction { get; set; } = null!;
        [Required, Range(1, Int64.MaxValue)]
        public long? Responsibility { get; set; }
        [Required]
        public string? ClosureDate { get; set; } = null!;
        [Required, Range(1, Int64.MaxValue)]
        public long? ExercisesState { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? TopTestMethodId { get; set; }

    }

    public class BcmEtTableTopMethodVerificationEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        public string? ProposedAction { get; set; } = null!;
        [Required, Range(1, Int64.MaxValue)]
        public long? Responsibility { get; set; }
        [Required]
        public string? ClosureDate { get; set; } = null!;
        [Required, Range(1, Int64.MaxValue)]
        public long? ExercisesState { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? TopTestMethodId { get; set; }
    }

    public class BcmEtTableTopMethodVerificationFilterDto
    {



        public string? ProposedAction { get; set; } = "";

        public long? Responsibility { get; set; } = 0;

        public string? ClosureDate { get; set; } = "";


        public long? ExercisesState { get; set; } = 0;
        public long? TopTestMethodId { get; set; } = 0;

    }
}
