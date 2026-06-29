using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.WCP

{
    [Keyless]
    public partial class BcmWcpExternalCommunicationVw
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? AudianceName { get; set; }

        public string? TeamName { get; set; }

        [Column("WCPlanId")]
        public long? WcplanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
