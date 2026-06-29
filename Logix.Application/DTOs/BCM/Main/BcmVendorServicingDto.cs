using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Main
{
    public class BcmVendorServicingDto //BcmVendorServicing
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool? IsDeleted { get; set; } = false;
    }

    public class BcmVendorServicingAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
    }

    public class BcmVendorServicingEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
    }
    public class BcmVendorServicingFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
    }
}
