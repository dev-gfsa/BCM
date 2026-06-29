using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Main
{
    public class BcmVendorVendorServicingDto //VendorVendorServicing
    {
        public long? Id { get; set; }

        public long? BcmVendorId { get; set; }
        public long? BcmVendorServicingId { get; set; }
        public bool? IsDeleted { get; set; } = false;

        public BcmVendorDto? BcmVendor { get; set; } = null;
        public BcmVendorServicingDto? BcmVendorServicing { get; set; } = null;
    }

    public class BcmVendorVendorServicingAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long BcmVendorId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmVendorServicingId { get; set; }
    }

    public class BcmVendorVendorServicingEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmVendorId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmVendorServicingId { get; set; }
    }
    public class BcmVendorVendorServicingFilterDto
    {
        [CustomRequired("This is Required")]
        public long? BcmVendorId { get; set; } = null;
        public long? BcmVendorServicingId { get; set; } = null;
    }
}
