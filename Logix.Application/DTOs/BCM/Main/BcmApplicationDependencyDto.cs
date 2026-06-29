using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;
using Logix.Domain.BCM.Main;

namespace Logix.Application.DTOs.BCM.Main
{
    public class BcmApplicationDependencyDto //ApplicationDependency
    {
        public long? Id { get; set; }

        public long? BcmApplicationId { get; set; }
        public long? DependencyId { get; set; }
        public bool? IsDeleted { get; set; } = false;

        public BcmApplication? Dependency { get; set; } = null;
        public BcmApplication? BcmApplication { get; set; } = null;
    }

    public class BcmApplicationDependencyAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long BcmApplicationId { get; set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? DependencyId { get; set; }
    }

    public class BcmApplicationDependencyEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmApplicationId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? DependencyId { get; set; }
    }
    public class BcmApplicationDependencyFilterDto
    {
        [CustomRequired("This is Required")]
        public long? BcmApplicationId { get; set; } = null;
        public long? DependencyId { get; set; } = null;
    }
}
