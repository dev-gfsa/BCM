using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.CR
{
    public class BcmCrThreatsClassDto
    {

        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmCrThreatsClassAddDto
    {
        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

    }

    public class BcmCrThreatsClassEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
    }

    public class BcmCrThreatsClassFilterDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }

    }

}
