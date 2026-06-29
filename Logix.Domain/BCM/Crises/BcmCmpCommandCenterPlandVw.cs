using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpCommandCenterPlandVw
    {
        public long Id { get; set; }
        public long? BcmCommandCenterId { get; set; }
        public string? CommandCenterName { get; set; }
        public string? PositionsName { get; set; }
        public string? Responsibility { get; set; }
        [Column("PrimaryLocation_Name")]
        public string? PrimaryLocationName { get; set; }
        [Column("Alternate_LocationName")]
        public string? AlternateLocationName { get; set; }
        public long? PlanId { get; set; }
        [StringLength(250)]
        public string PlanName { get; set; } = null!;
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
