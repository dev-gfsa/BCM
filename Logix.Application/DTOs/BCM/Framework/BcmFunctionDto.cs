using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmFunctionDto //Function
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Activity { get; set; }

        public bool? IsDeleted { get; set; } = false;
    }

    public class BcmFunctionAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Activity { get; set; }
    }

    public class BcmFunctionEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Activity { get; set; }
    }

    public class BcmFunctionFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string? Activity { get; set; } = string.Empty;
    }
}
