using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmReturnChecklistDto //ReturnChecklist
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? VerificationStatus { get; set; }

        public bool? IsDeleted { get; set; } = false;
    }

    public class BcmReturnChecklistAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? VerificationStatus { get; set; }
    }

    public class BcmReturnChecklistEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? VerificationStatus { get; set; }
    }

    public class BcmReturnChecklistFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string? VerificationStatus { get; set; } = string.Empty;
    }
}
