using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpExternalVendorCommuncationDto
    {
        public long? Id { get; set; }
        public long? VendorId { get; set; }
        public string? Name { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        public string? CommType { get; set; }
        public long? BcmCrisesEventId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpExternalVendorCommuncationAddDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? VendorId { get; set; }

        [Required]

        public string? Name { get; set; } = null!;

        [Required]
        [Phone]
        public string? Mobile { get; set; } = null!;
        [Required]
        [EmailAddress]
        public string? Email { get; set; } = null!;
        [Required]
        public string? CommType { get; set; } = null!;
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? BcmCrisesEventId { get; set; }


    }

    public class BcmCmpExternalVendorCommuncationEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [Required]
        [Range(1, Int64.MaxValue)]
        public long? VendorId { get; set; }

        [Required]

        public string? Name { get; set; } = null!;
        [Required]
        [Phone]

        public string? Mobile { get; set; } = null!;
        [Required]
        [EmailAddress]
        public string? Email { get; set; } = null!;

        [Required]

        public string? CommType { get; set; } = null!;

        [Required]
        [Range(1, Int64.MaxValue)]

        public long? BcmCrisesEventId { get; set; }

    }

    public class BcmCmpExternalVendorCommuncationFilterDto
    {
        public long? Id { get; set; } = null;
        public long? VendorId { get; set; }
        public string? Name { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        public string? CommType { get; set; }
        public long? BcmCrisesEventId { get; set; }

    }
}
