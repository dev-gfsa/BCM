using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtCallTreeReviewCommentDto
    {

        public long Id { get; set; }
        public long? BcmEmpid { get; set; }
        public long? BcmPositionId { get; set; }
        public string? Comment { get; set; }
        public string? Signatures { get; set; }
        public long? CallTreeExerciseMethodId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmEtCallTreeReviewCommentAddDto
    {


        [Required, Range(1, Int64.MaxValue)]
        public long? BcmEmpid { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmPositionId { get; set; }
        public string? Comment { get; set; }
        public string? Signatures { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? CallTreeExerciseMethodId { get; set; }
    }

    public class BcmEtCallTreeReviewCommentEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmEmpid { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmPositionId { get; set; }
        public string? Comment { get; set; }
        public string? Signatures { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? CallTreeExerciseMethodId { get; set; }
    }

    public class BcmEtCallTreeReviewCommentFilterDto
    {


        public long? BcmEmpid { get; set; } = 0;
        public long? BcmPositionId { get; set; } = 0;
        public string? Comment { get; set; } = "";
        public string? Signatures { get; set; } = "";
        public long? CallTreeExerciseMethodId { get; set; } = 0;


    }
}
