using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpCriseTypeDto
    {

        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }

        public bool? IsDeleted { get; set; }
        public string? Color { get; set; }
    }

    public class BcmCmpCriseTypeAddDto
    {


        [Required]
        public string? Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Color { get; set; }
    }

    public class BcmCmpCriseTypeEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        public string? Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Color { get; set; }


    }

    public class BcmCmpCriseTypeFilterDto
    {


        public string? Name { get; set; } = "";
        public string? Description { get; set; } = "";
        public string? Color { get; set; } = "";


    }
}
