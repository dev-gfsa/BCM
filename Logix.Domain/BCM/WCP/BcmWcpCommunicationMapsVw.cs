using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.WCP
{
    [Keyless]
    public partial class BcmWcpCommunicationMapsVw
    {
        public long Id { get; set; }
        public long? AudianceTypeId { get; set; }
        public string? Category { get; set; }
        public string? Subject { get; set; }
        public DateTime? Dateupdate { get; set; }
        [Column("Concer&Question")]
        public string? ConcerQuestion { get; set; }
        [Column("WCPlanId")]
        public long? WcplanId { get; set; }
        public bool? IsDeleted { get; set; }
        public string? AudianceType { get; set; }
    }
}
