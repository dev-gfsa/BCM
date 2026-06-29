using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpCasueDto
    {

        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? BcmCmpCriseTypeId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpCasueAddDto
    {
        [Required]
        public string? Name { get; set; } = null!;

        public string? Description { get; set; }

        [Required, Range(1, Int64.MaxValue)]
        public long? BcmCmpCriseTypeId { get; set; }



    }

    public class BcmCmpCasueEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        public string? Name { get; set; } = null!;

        public string? Description { get; set; }

        [Required, Range(1, Int64.MaxValue)]
        public long? BcmCmpCriseTypeId { get; set; }

    }

    public class BcmCmpCasueFilterDto
    {
        public string? Name { get; set; } = "";
        public string? Description { get; set; } = "";

        public long? BcmCmpCriseTypeId { get; set; } = 0;

    }

}
