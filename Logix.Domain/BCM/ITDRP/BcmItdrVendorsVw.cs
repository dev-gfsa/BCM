using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.ITDRP
{
    public partial class BcmItdrVendorsVw
    {
        public long Id { get; set; }

        public bool? IsDeleted { get; set; }

        [Column("ITDRPlanId")]
        public long? ItdrplanId { get; set; }

        public long? VendorId { get; set; }

        public long? ExternalCommunicationChannelsId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Services { get; set; }

        public string? ContractExpiration { get; set; }

        public string? Address { get; set; }

        public string? BusinessImpact { get; set; }

        public long? BcmContactId { get; set; }

        [Unicode(false)]
        public string? ExtCommunicationChannelName { get; set; } = null!;

        [Unicode(false)]
        public string? ExtComunicationChannelDescription { get; set; }

        public string? Expr1 { get; set; }

        public string? Mobile { get; set; }

        public string? Landline { get; set; }

        public string? Email { get; set; }

        public long? Type { get; set; }

        public string? StartTime { get; set; }

        public string? EndTime { get; set; }
    }


}
