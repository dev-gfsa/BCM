using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpDamagedAssetsDetailVw
    {
        public long Id { get; set; }
        public long? DisruptionAffectedTypeId { get; set; }
        [StringLength(100)]
        public string? AffectedType { get; set; }
        public string DisruptionNatureDescription { get; set; } = null!;
        public long? DamageAssetId { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
