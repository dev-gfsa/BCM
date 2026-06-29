using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.WCP

{
    [Keyless]
    public partial class BcmWcpCommunicationStructureVw
    {
        public long Id { get; set; }

        public long? InfoTypeId { get; set; }

        [Column("Information_Type")]
        public string? InformationType { get; set; }

        public long? CommEntityId { get; set; }

        public string? EntityName { get; set; }
        public string? EntityDescription { get; set; }

        public long? IsRequired { get; set; }

        [Column("WCPlanId")]
        public long? WcplanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
