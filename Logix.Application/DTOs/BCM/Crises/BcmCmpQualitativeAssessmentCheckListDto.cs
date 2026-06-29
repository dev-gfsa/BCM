using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.JsonPatch.Internal;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpQualitativeAssessmentCheckListDto
    {

        [Key]
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? CrisesEventId { get; set; }

        public bool? IsDeleted { get; set; }

        public List<BcmCmpQualitativeAssessmentCheckListItemDto?> QualitativeAssessmentCheckListItem { get; set; }
    }

    public class BcmCmpQualitativeAssessmentCheckListAddDto
    {

        [Required]
        public string? Name { get; set; } = null!;
        //[Required]
        public string? Description { get; set; }



        [Required]
        [Range(1, Int64.MaxValue)]
        public long? CrisesEventId { get; set; }

    }
    public class BcmCmpQualitativeAssessmentCheckListEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]

        public string? Name { get; set; } = null!;

        public string? Description { get; set; }




        [Required]
        [Range(1, Int64.MaxValue)]
        public long? CrisesEventId { get; set; }

    }
    public class BcmCmpQualitativeAssessmentCheckListFilterDto
    {


        public string? Name { get; set; } = "";

        public string? Description { get; set; } = "";

        public long? CrisesEventId { get; set; } = 0;

    }
}
