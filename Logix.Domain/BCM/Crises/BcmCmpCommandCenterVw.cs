using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpCommandCenterVw
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public long? CenterChairId { get; set; }
        [Column("Positions_Name")]
        public string? PositionsName { get; set; }
        public string? Responsibility { get; set; }
        [Column("PrimaryLocation_Name")]
        public string? PrimaryLocationName { get; set; }
        public long? PrimaryLocationId { get; set; }
        public long? AlternateLocationId { get; set; }
        [Column("AlternateLocation_Name")]
        public string? AlternateLocationName { get; set; }
        public long? PlanId { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
