using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtExercisesRecordDto
    {

        public long Id { get; set; }
        public string? Title { get; set; }
        public string? Time { get; set; }

        public string? Url { get; set; }
        public string? DisposalMode { get; set; }
        public long? AuthorityforDisposal { get; set; }
        public long? ExerciseId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmEtExercisesRecordAddDto
    {

        [Required]
        public string? Title { get; set; } = null!;
        public string? Time { get; set; }
        public IFormFile? File { get; set; }
        public string? Url { get; set; }
        public string? DisposalMode { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? AuthorityforDisposal { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? ExerciseId { get; set; }

    }

    public class BcmEtExercisesRecordEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        public string? Title { get; set; } = null!;
        public string? Time { get; set; }
        public IFormFile? File { get; set; }
        public string? Url { get; set; }
        public string? DisposalMode { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? AuthorityforDisposal { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? ExerciseId { get; set; }

    }

    public class BcmEtExercisesRecordFilterDto
    {

        public string? Title { get; set; } = "";
        public string? Time { get; set; } = "";


        public string? DisposalMode { get; set; } = "";
        public long? AuthorityforDisposal { get; set; } = 0;
        public long? ExerciseId { get; set; } = 0;

    }
}
