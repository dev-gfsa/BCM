using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.IAP
{
    [Keyless]
    public partial class BcmIapAuditScheduleAuthorsVw
    {
        public long Id { get; set; }

        public long? ScheduleId { get; set; }

        public bool? IsDeleted { get; set; }

        [Column("autherId")]
        public long? AutherId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Email { get; set; }

        public string? Mobile { get; set; }

        public string? Address { get; set; }
    }

}
