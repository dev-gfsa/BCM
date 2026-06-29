using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Framework;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_Vendors")]
    public partial class BcmVendor : BaseTraceEntity //Vendor 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Services { get; set; }
        public string? ContractExpiration { get; set; }
        public string? Address { get; set; }
        public string? BusinessImpact { get; set; }
        public long? BcmContactId { get; set; }

        public string? ProductOffering { get; set; }
        public string? AssociationYear { get; set; }
        public string? ContactPerson { get; set; }
        public string? Designation { get; set; }
        public string? PhoneNo { get; set; }
        public string? EmailAddress { get; set; }
        public string? MobileNo { get; set; }
        public string? PostalAddress { get; set; }
        public long? BcmEmployeeId { get; set; }

        public virtual BcmContact? BcmContact { get; set; }
        public virtual BcmEmployee? BcmEmployee { get; set; }
    }
}
