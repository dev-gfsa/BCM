using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpTargetAudianceTypeDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }

        public bool? IsDeleted { get; set; }
    }


    public class BcmCmpTargetAudianceTypeAddDto
    {
        [Required]
        public string? Name { get; set; } = null!;
        public string? Description { get; set; }

    }


    public class BcmCmpTargetAudianceTypeEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        public string? Name { get; set; } = null!;
        public string? Description { get; set; }

    }


    public class BcmCmpTargetAudianceTypeFilterDto
    {

        public string? Name { get; set; } = "";
        public string? Description { get; set; } = "";

    }
}
