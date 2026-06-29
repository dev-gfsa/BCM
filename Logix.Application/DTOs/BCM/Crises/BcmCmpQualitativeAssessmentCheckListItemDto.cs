using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpQualitativeAssessmentCheckListItemDto
    {


        public long? Id { get; set; }
        public string? Description { get; set; }

        public bool? Crisis { get; set; }
        public bool? Incident { get; set; }
        public string? Comment { get; set; }
        public long? CheckListId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpQualitativeAssessmentCheckListItemAddDto
    {


        public long? Id { get; set; }
        [Required]
        public string? Description { get; set; } = null!;

        public bool? Crisis { get; set; }
        public bool? Incident { get; set; }
        public string? Comment { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? CheckListId { get; set; }

    }

    public class BcmCmpQualitativeAssessmentCheckListItemEditDto
    {


        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        public string? Description { get; set; } = null!;

        public bool? Crisis { get; set; }
        public bool? Incident { get; set; }
        public string? Comment { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? CheckListId { get; set; }
    }

    public class BcmCmpQualitativeAssessmentCheckListItemFilterDto
    {



        public string? Description { get; set; } = "";

        public bool? Crisis { get; set; }
        public bool? Incident { get; set; }
        public string? Comment { get; set; } = "";
        public long? CheckListId { get; set; } = 0;

    }
}
