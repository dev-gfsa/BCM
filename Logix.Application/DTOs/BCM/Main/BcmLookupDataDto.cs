using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Main
{
    public class BcmLookupDataDto //LookupData
    {
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? BcmLookupCategoryId { get; set; }

        public string? Color { get; set; }
        public long? Value { get; set; }
        public bool IsActive { get; set; } = true;
        public bool? IsDeleted { get; set; }
        public BcmLookupCategoryDto? BcmLookupCategory { get; set; }
    }

    public class BcmLookupDataAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        public string? Color { get; set; }
        public long? Value { get; set; }

        [CustomRequired("This is Required")]
        public long? BcmLookupCategoryId { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class BcmLookupDataEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        public string? Color { get; set; }
        public long? Value { get; set; }
        [CustomRequired("This is Required")]
        public long? BcmLookupCategoryId { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class BcmLookupDataFilterDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long BcmLookupCategoryId { get; set; }
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
    }
}
