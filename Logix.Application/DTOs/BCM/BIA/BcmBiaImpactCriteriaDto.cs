using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BIA
{
    public class BcmBiaImpactCriteriaDto //BiaImpactCriteria
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Color { get; set; }

        public bool? IsDeleted { get; set; } = false;
    }

    public class BcmBiaImpactCriteriaAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        //[CustomRequired("This is Required")]
        public string? Color { get; set; }
    }

    public class BcmBiaImpactCriteriaEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        //[CustomRequired("This is Required")]
        public string? Color { get; set; }
    }

    public class BcmBiaImpactCriteriaFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string? Color { get; set; } = string.Empty;
    }
}
