using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmPolicyDto //Policy
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        //public string? Title { get; set; }
        public string? DateCreated { get; set; }
        public string? Version { get; set; }
        public string? DateApproved { get; set; }
        public string? PolicyStatement { get; set; }
        public string? FinancialYear { get; set; }
        public bool? IsDeleted { get; set; } = false;
    }

    public class BcmPolicyAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string Name { get; set; }
        //public string? Title { get; set; }
        //[CustomRequired("This is Required")]
        public string? DateCreated { get; set; }
        //[CustomRequired("This is Required")]
        public string? Version { get; set; }
        //[CustomRequired("This is Required")]
        public string? DateApproved { get; set; }
        //[CustomRequired("This is Required")]
        public string? PolicyStatement { get; set; }
        //[CustomRequired("This is Required")]
        public string? FinancialYear { get; set; }
    }

    public class BcmPolicyEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        //public string? Title { get; set; }

        //[CustomRequired("This is Required")]
        public string? DateCreated { get; set; }

        //[CustomRequired("This is Required")]
        public string? Version { get; set; }

        //[CustomRequired("This is Required")]
        public string? DateApproved { get; set; }

        //[CustomRequired("This is Required")]
        public string? PolicyStatement { get; set; }

        //[CustomRequired("This is Required")]
        public string? FinancialYear { get; set; }
    }

    public class BcmPolicyFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        //public string? Title { get; set; } = string.Empty;
        public string? DateCreated { get; set; } = string.Empty;
        public string? Version { get; set; } = string.Empty;
        public string? DateApproved { get; set; } = string.Empty;
        public string? PolicyStatement { get; set; } = string.Empty;
        public string? FinancialYear { get; set; } = string.Empty;
    }
}
