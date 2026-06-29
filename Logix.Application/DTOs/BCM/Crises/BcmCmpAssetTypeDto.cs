using System.ComponentModel.DataAnnotations;

namespace Logix.Domain.BCM.Crises
{
    public class BcmCmpAssetTypeDto
    {


        public long Id { get; set; }

        public string Name { get; set; }
        public string? Description { get; set; }


        public bool? IsDeleted { get; set; }
        public string? Color { get; set; }
    }
    public class BcmCmpAssetTypeAddDto
    {


        [Required]
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public string? Color { get; set; }

    }

    public class BcmCmpAssetTypeEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        public string Name { get; set; } = null!;


        public string? Description { get; set; }

        public string? Color { get; set; }
    }

    public class BcmCmpAssetTypeFilterDto
    {

        public string? Name { get; set; }

        public string? Description { get; set; }
        public string? Color { get; set; }

    }
}

