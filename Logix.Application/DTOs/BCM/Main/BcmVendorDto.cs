using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Main
{
    public class BcmVendorDto //Vendor
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        [CustomDisplay("Name", "BCM")]
        public string? Name { get; set; }

        [CustomDisplay("Description", "BCM")]
        public string? Description { get; set; }

        [CustomDisplay("Services", "BCM")]
        public string? Services { get; set; }

        [CustomDisplay("ContractExpiration", "BCM")]
        public string? ContractExpiration { get; set; }

        [CustomDisplay("Address", "BCM")]
        public string? Address { get; set; }

        [CustomDisplay("BusinessImpact", "BCM")]
        public string? BusinessImpact { get; set; }

        public string? ProductOffering { get; set; }
        public string? AssociationYear { get; set; }
        public string? ContactPerson { get; set; }
        public string? Designation { get; set; }
        public string? PhoneNo { get; set; }
        public string? EmailAddress { get; set; }
        public string? MobileNo { get; set; }
        public string? PostalAddress { get; set; }
        public long? BcmEmployeeId { get; set; }

        public long? BcmContactId { get; set; }
        public bool? IsDeleted { get; set; } = false;
        public BcmContactDto? BcmContact { get; set; } = null;
        public BcmEmployeeDto? BcmEmployee { get; set; } = null;
    }

    public class BcmVendorAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        [CustomDisplay("Name", "BCM")]
        public string? Name { get; set; }

        [CustomDisplay("Description", "BCM")]
        public string? Description { get; set; }

        [CustomDisplay("Services", "BCM")]
        public string? Services { get; set; }

        [CustomDisplay("ContractExpiration", "BCM")]
        public string? ContractExpiration { get; set; }

        [CustomDisplay("Address", "BCM")]
        public string? Address { get; set; }

        [CustomDisplay("BusinessImpact", "BCM")]
        public string? BusinessImpact { get; set; }

        public string? ProductOffering { get; set; }
        public string? AssociationYear { get; set; }
        public string? ContactPerson { get; set; }
        public string? Designation { get; set; }
        public string? PhoneNo { get; set; }
        public string? EmailAddress { get; set; }
        public string? MobileNo { get; set; }
        public string? PostalAddress { get; set; }
        public long? BcmEmployeeId { get; set; }

        public long? BcmContactId { get; set; }
    }

    public class BcmVendorEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }


        [CustomRequired("This is Required")]
        [CustomDisplay("Name", "BCM")]
        public string? Name { get; set; }

        [CustomDisplay("Description", "BCM")]
        public string? Description { get; set; }

        [CustomDisplay("Services", "BCM")]
        public string? Services { get; set; }

        [CustomDisplay("ContractExpiration", "BCM")]
        public string? ContractExpiration { get; set; }

        [CustomDisplay("Address", "BCM")]
        public string? Address { get; set; }

        [CustomDisplay("BusinessImpact", "BCM")]
        public string? BusinessImpact { get; set; }

        public string? ProductOffering { get; set; }
        public string? AssociationYear { get; set; }
        public string? ContactPerson { get; set; }
        public string? Designation { get; set; }
        public string? PhoneNo { get; set; }
        public string? EmailAddress { get; set; }
        public string? MobileNo { get; set; }
        public string? PostalAddress { get; set; }
        public long? BcmEmployeeId { get; set; }

        public long? BcmContactId { get; set; }

    }
    public class BcmVendorFilterDto
    {
        public long? Id { get; set; }
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string? Services { get; set; } = string.Empty;
        public string? ContractExpiration { get; set; } = string.Empty;
        public string? Address { get; set; } = string.Empty;
        public string? BusinessImpact { get; set; } = string.Empty;
        public long? BcmContactId { get; set; } = null;

        public string? ProductOffering { get; set; } = string.Empty;
        public string? AssociationYear { get; set; } = string.Empty;
        public string? ContactPerson { get; set; } = string.Empty;
        public string? Designation { get; set; } = string.Empty;
        public string? PhoneNo { get; set; } = string.Empty;
        public string? EmailAddress { get; set; } = string.Empty;
        public string? MobileNo { get; set; } = string.Empty;
        public string? PostalAddress { get; set; } = string.Empty;
        public long? BcmEmployeeId { get; set; } = null;

    }
}
