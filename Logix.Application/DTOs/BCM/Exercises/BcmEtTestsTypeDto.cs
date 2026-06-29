using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtTestsTypeDto
    {

        public long Id { get; set; }
        public string? Name { get; set; }
        public string? RelatedProcesses { get; set; }
        public string? Description { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmEtTestsTypeAddDto
    {

        [Required]
        public string? Name { get; set; } = null!;
        public string? RelatedProcesses { get; set; }
        public string? Description { get; set; }

    }

    public class BcmEtTestsTypeEditDto
    {
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        public string? Name { get; set; } = null!;

        public string? RelatedProcesses { get; set; }

        public string? Description { get; set; }
    }

    public class BcmEtTestsTypeFilterDto
    {


        public string? Name { get; set; } = "";
        public string? RelatedProcesses { get; set; } = "";
        public string? Description { get; set; } = "";

    }
}
