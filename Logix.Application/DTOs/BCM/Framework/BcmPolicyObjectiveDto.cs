using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmPolicyObjectiveDto //PolicyObjective
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public long? BcmPolicyId { get; set; }
        public bool? IsDeleted { get; set; } = false;
        public BcmPolicyDto? BcmPolicy { get; set; } = null;
    }

    public class BcmPolicyObjectiveAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }


        public long? BcmPolicyId { get; set; }
    }

    public class BcmPolicyObjectiveEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }


        public long? BcmPolicyId { get; set; }
    }

    public class BcmPolicyObjectiveFilterDto
    {
        public string? Name { get; set; } = string.Empty;


        public long? BcmPolicyId { get; set; } = null;
    }
}
