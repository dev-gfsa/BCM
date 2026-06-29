using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtCheckListExerciseReviewCommentDto
    {
        public long Id { get; set; }
        public long? BcmEmpid { get; set; }
        public long? BcmpositionId { get; set; }
        public string Comment { get; set; } = null!;
        public string? Signatures { get; set; }
        public long? ChlistExerciseMethodId { get; set; }

        public bool? IsDeleted { get; set; }

    }

    public class BcmEtCheckListExerciseReviewCommentAddDto
    {

        [Required, Range(1, Int64.MaxValue)]
        public long? BcmEmpid { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmpositionId { get; set; }

        public string? Comment { get; set; }
        public string? Signatures { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? ChlistExerciseMethodId { get; set; }



    }


    public class BcmEtCheckListExerciseReviewCommentEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmEmpid { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmpositionId { get; set; }

        public string? Comment { get; set; }
        public string? Signatures { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? ChlistExerciseMethodId { get; set; }



    }

    public class BcmEtCheckListExerciseReviewCommentFilterDto
    {

        public long? BcmEmpid { get; set; } = 0;
        public long? BcmpositionId { get; set; } = 0;
        public string Comment { get; set; } = "";
        public string? Signatures { get; set; } = "";
        public long? ChlistExerciseMethodId { get; set; } = 0;



    }
}
