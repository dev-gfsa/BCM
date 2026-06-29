using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BIA
{
    public class BcmBiaDependencyOwnerDto //BiaDependencyOwner
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? BcmBiaDependencyId { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmBiaDependencyDto? BcmBiaDependency { get; set; }
    }

    public class BcmBiaDependencyOwnerAddDto
    {
        public long? Id { get; private set; }

        public string? Name { get; set; }
        public string? Description { get; set; }

        [Range(1, Int64.MaxValue)]
        public long? BcmBiaDependencyId { get; set; }
    }

    public class BcmBiaDependencyOwnerEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaDependencyId { get; set; }
    }

    public class BcmBiaDependencyOwnerFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public long? BcmBiaDependencyId { get; set; } = null;
    }
}
