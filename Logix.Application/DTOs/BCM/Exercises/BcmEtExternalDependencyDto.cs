using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtExternalDependencyDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public long? BcmEmpId { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        public string? TypeofService { get; set; }
        public long? SimTestMethodId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmEtExternalDependencyAddDto
    {

        public long? BcmEmpId { get; set; }

        [Required]
        public string? Name { get; set; } = null!;

        [Required]


        public string? Mobile { get; set; } = null!;
        [Required]
        public string? Email { get; set; } = null!;

        public string? TypeofService { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? SimTestMethodId { get; set; }

    }

    public class BcmEtExternalDependencyEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        public long? BcmEmpId { get; set; }

        [Required]
        public string? Name { get; set; } = null!;

        [Required]

        public string? Mobile { get; set; } = null!;
        [Required]
        public string? Email { get; set; } = null!;

        public string? TypeofService { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? SimTestMethodId { get; set; }
    }

    public class BcmEtExternalDependencyFilterDto
    {
        public string? Name { get; set; } = "";
        public long? BcmEmpId { get; set; } = 0;
        public string? Mobile { get; set; } = "";
        public string? Email { get; set; } = "";
        public string? TypeofService { get; set; } = "";
        public long? SimTestMethodId { get; set; } = 0;

    }


}
