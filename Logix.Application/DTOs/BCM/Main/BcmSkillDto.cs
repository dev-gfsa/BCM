using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Main
{
    public class BcmSkillDto
    {
        public long? Id { get; set; }
        //[Required]
        [CustomRequired("This is Required")]
        [CustomDisplay("Name", "BCM")]
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public class BcmSkillEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [CustomDisplay("Name", "BCM")]
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
    }

    public class BcmSkillFilterDto
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
