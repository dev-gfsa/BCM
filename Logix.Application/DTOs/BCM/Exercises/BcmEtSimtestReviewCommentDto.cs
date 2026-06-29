using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtSimtestReviewCommentDto
    {


        public long Id { get; set; }
        public long? Empid { get; set; }
        public long? Designation { get; set; }
        public string? Comment { get; set; }
        public string? Signatures { get; set; }
        public long? SimTestMethodId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmEtSimtestReviewCommentAddDto
    {

        [Required, Range(1, Int64.MaxValue)]
        public long? Empid { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? Designation { get; set; }

        public string? Comment { get; set; }
        public string? Signatures { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? SimTestMethodId { get; set; }


    }

    public class BcmEtSimtestReviewCommentEditDto
    {

        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [Required, Range(1, Int64.MaxValue)]
        public long? Empid { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? Designation { get; set; }

        public string? Comment { get; set; }
        public string? Signatures { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? SimTestMethodId { get; set; }

    }

    public class BcmEtSimtestReviewCommentFilterDto
    {



        public long? Empid { get; set; } = 0;
        public string? Name { get; set; } = "";
        public long? Designation { get; set; } = 0;
        public string? Comment { get; set; } = "";
        public string? Signatures { get; set; } = "";
        public long? SimTestMethodId { get; set; } = 0;

    }
}
