using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpImpcatedVendorsByEventDto
    {


        public long Id { get; set; }
        public long? VendorId { get; set; }
        public string? Description { get; set; }
        public long? CrisesEventId { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpImpcatedVendorsByEventAddDto
    {
        [CustomRequired]
        //[Range(1,9)]
        [Range(1, Int64.MaxValue)]
        public long? VendorId { get; set; }
        public string? Description { get; set; }

        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? CrisesEventId { get; set; }

    }

    public class BcmCmpImpcatedVendorsByEventEditDto
    {

        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? VendorId { get; set; }

        public string? Description { get; set; }

        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? CrisesEventId { get; set; }

    }

    public class BcmCmpImpcatedVendorsByEventFilterDto
    {



        public long? VendorId { get; set; } = 0;
        public string? Description { get; set; } = "";
        public long? CrisesEventId { get; set; } = 0;

    }
}
