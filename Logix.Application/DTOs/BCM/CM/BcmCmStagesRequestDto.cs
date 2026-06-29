using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.CM
{
    public class BcmCmStagesRequestDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Color { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmCmStagesRequestRepoer
    {
        public long Id { get; set; }
        public string Name { get; set; } = null!;

        public string? Color { get; set; }

        public int? Count { get; set; }

    }

    public class BcmCmStagesRequestAddDto
    {
        public long? Id { get; set; }
        [Required]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        public string? Color { get; set; } = null!;


    }

    public class BcmCmStagesRequestEditeDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Color { get; set; }


    }
    public class BcmCmStagesRequestFilterDto
    {

        public string Name { get; set; } = "";
        public string? Description { get; set; } = "";
        public string? Color { get; set; } = "";


    }
}
