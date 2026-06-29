using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtTableTopMethodReviewCommentDto
    {
        public long Id { get; set; }
        public long? BcmEmpid { get; set; }
        public long? Designation { get; set; }
        public string? Comment { get; set; }
        public string? Signatures { get; set; }
        public long? TopTestMethodId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmEtTableTopMethodReviewCommentAddDto
    {

        [Required, Range(1, Int64.MaxValue)]
        public long? BcmEmpid { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? Designation { get; set; }

        public string? Comment { get; set; } = null!;

        public string? Signatures { get; set; } = null!;

        [Required, Range(1, Int64.MaxValue)]
        public long? TopTestMethodId { get; set; }
    }

    public class BcmEtTableTopMethodReviewCommentEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? BcmEmpid { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? Designation { get; set; }

        public string? Comment { get; set; } = null!;

        public string? Signatures { get; set; } = null!;

        [Required, Range(1, Int64.MaxValue)]
        public long? TopTestMethodId { get; set; }

    }

    public class BcmEtTableTopMethodReviewCommentFilterDto
    {

        public long? BcmEmpid { get; set; } = 0;
        public long? Designation { get; set; } = 0;
        public string? Comment { get; set; } = "";
        public string? Signatures { get; set; } = "";
        public long? TopTestMethodId { get; set; } = 0;

    }
}
