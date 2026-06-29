using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BIA
{
    // الفئات الرئيسية
    public class BcmBiaBFCategoryDto // BiaBFCategory
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? BcmBiaAssessmentId { get; set; }
        public long? OptionListId { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmBiaAssessmentDto? BcmBiaAssessment { get; set; }
        public BcmLookupDataDto? OptionList { get; set; }
        public List<BcmBiaBFOptionDto>? BFOptionDto { get; set; }
    }

    public class BcmBiaBFCategoryVW // BcmBiaBFCategoryVW
    {
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? BcmBiaAssessmentId { get; set; }
        public long? OptionListId { get; set; }
        public string Optionname { get; set; }
        public List<BcmBiaBFOptionvw>? BFOptionDto { get; set; }
    }

    // الفئات الفرعية
    public class BcmBiaBFOptionvw
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? BcmBiaBFCategoryId { get; set; }
        public string answer { get; set; }
    }

    // فئات الإضافة
    public class BcmBiaBFCategoryAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }
        public long? OptionListId { get; set; }
    }

    // فئات التعديل
    public class BcmBiaBFCategoryEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaAssessmentId { get; set; }
        public long? OptionListId { get; set; }
    }

    public class BcmBiaBFCategoryEditOptionListDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? OptionListId { get; set; }
    }

    // فئات التصفية
    public class BcmBiaBFCategoryFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public long? BcmBiaAssessmentId { get; set; } = null;
        public long? OptionListId { get; set; } = null;
    }
}