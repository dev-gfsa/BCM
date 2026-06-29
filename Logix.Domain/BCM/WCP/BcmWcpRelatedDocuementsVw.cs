using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.WCP
{
    [Keyless]
    public partial class BcmWcpRelatedDocuementsVw
    {
        public long Id { get; set; }

        public long DocumentId { get; set; }

        public string? Name { get; set; }

        public string? ExpiryDate { get; set; }

        public string? AccessPermission { get; set; }

        [Column("URL")]
        public string? Url { get; set; }

        public string? Description { get; set; }

        [Column("WCPlanId")]
        public long WcplanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
