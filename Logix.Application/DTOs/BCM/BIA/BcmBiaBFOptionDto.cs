using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BIA
{
    public class BcmBiaBFOptionDto //BiaBFOption
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? BcmBiaBFCategoryId { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmBiaBFCategoryDto? BcmBiaBFCategory { get; set; }
    }

    public class BcmBiaBFOptionAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaBFCategoryId { get; set; }
    }

    public class BcmBiaBFOptionEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaBFCategoryId { get; set; }
    }

    public class BcmBiaBFOptionFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public long? BcmBiaBFCategoryId { get; set; } = null;
        public long? BcmBiaAssessmentId { get; set; } = null;
    }
}
