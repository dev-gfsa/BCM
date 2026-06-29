using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmPolicyRequirementDto //PolicyRequirement
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public long? BcmPolicyId { get; set; }
        public bool? IsDeleted { get; set; } = false;
        public BcmPolicyDto? BcmPolicy { get; set; } = null;
    }

    public class BcmPolicyRequirementAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmPolicyId { get; set; }
    }

    public class BcmPolicyRequirementEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmPolicyId { get; set; }
    }

    public class BcmPolicyRequirementFilterDto
    {
        public string? Name { get; set; } = string.Empty;

        [CustomRequired("This is Required")]
        public long? BcmPolicyId { get; set; } = null;
    }
}
