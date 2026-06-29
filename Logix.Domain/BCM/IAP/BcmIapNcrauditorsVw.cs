using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.IAP
{
    [Keyless]
    public partial class BcmIapNcrauditorsVw
    {
        public long Id { get; set; }

        public bool? IsDeleted { get; set; }

        [Column("NCRId")]
        public long? Ncrid { get; set; }

        public long? AuditorId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Email { get; set; }

        public string? Mobile { get; set; }

        public string? Address { get; set; }
    }

}
